//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule reference-type
	//

	[DataContract]
	public class	reference_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule reference-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule reference-type
		{
			g_reference_type_1 = 1,	// class-type

			g_reference_type_2 = 2,	// interface-type

			g_reference_type_3 = 3,	// array-type

			g_reference_type_4 = 4,	// delegate-type

			g_reference_type_5 = 5,	// dynamic

		};
		#endregion
		#region production markers associated with the syntax rule reference-type

		// markers associated with production: reference-type -> class-type

		public enum production_marker_1 : ushort
		{
			m_class_type,
			final
		};

		// markers associated with production: reference-type -> interface-type

		public enum production_marker_2 : ushort
		{
			m_interface_type,
			final
		};

		// markers associated with production: reference-type -> array-type

		public enum production_marker_3 : ushort
		{
			m_array_type,
			final
		};

		// markers associated with production: reference-type -> delegate-type

		public enum production_marker_4 : ushort
		{
			m_delegate_type,
			final
		};

		// markers associated with production: reference-type -> dynamic

		public enum production_marker_5 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule reference-type

		// Constructor declaration(s) associated with production(s) of syntax rule reference-type

		//
		// Constructor associated with the following production(s)
		// reference-type -> class-type

		//

		public reference_type (class_type p_class_type) : base ((uint) ProductionID._reference_type_ID, (uint) production_kind.g_reference_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_class_type = p_class_type;
		}

		//
		// Constructor associated with the following production(s)
		// reference-type -> interface-type

		//

		public reference_type (interface_type p_interface_type) : base ((uint) ProductionID._reference_type_ID, (uint) production_kind.g_reference_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_type = p_interface_type;
		}

		//
		// Constructor associated with the following production(s)
		// reference-type -> array-type

		//

		public reference_type (array_type p_array_type) : base ((uint) ProductionID._reference_type_ID, (uint) production_kind.g_reference_type_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_array_type = p_array_type;
		}

		//
		// Constructor associated with the following production(s)
		// reference-type -> delegate-type

		//

		public reference_type (delegate_type p_delegate_type) : base ((uint) ProductionID._reference_type_ID, (uint) production_kind.g_reference_type_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_type = p_delegate_type;
		}

		//
		// Constructor associated with the following production(s)
		// reference-type -> dynamic

		//

		public reference_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._reference_type_ID, (uint) production_kind.g_reference_type_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_dynamic = p_token;
		}

		public reference_type () { }

		// Copy constructor

		public reference_type (reference_type p_reference_type) : base (p_reference_type.id, p_reference_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_reference_type.appInfo;
			switch ((production_kind) p_reference_type.kind)
			{
				case production_kind.g_reference_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class_type = (p_reference_type.m_class_type != null) ? new class_type (p_reference_type.m_class_type) : null) != null) m_class_type.parent = this;
					break;
				case production_kind.g_reference_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_type = (p_reference_type.m_interface_type != null) ? new interface_type (p_reference_type.m_interface_type) : null) != null) m_interface_type.parent = this;
					break;
				case production_kind.g_reference_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_array_type = (p_reference_type.m_array_type != null) ? new array_type (p_reference_type.m_array_type) : null) != null) m_array_type.parent = this;
					break;
				case production_kind.g_reference_type_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_type = (p_reference_type.m_delegate_type != null) ? new delegate_type (p_reference_type.m_delegate_type) : null) != null) m_delegate_type.parent = this;
					break;
				case production_kind.g_reference_type_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_dynamic = (p_reference_type.m_dynamic != null) ? new SyntaxTreeToken (p_reference_type.m_dynamic) : null) != null) m_dynamic.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "reference_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new reference_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_class_type?.Dispose ();
			m_interface_type?.Dispose ();
			m_array_type?.Dispose ();
			m_delegate_type?.Dispose ();
			m_dynamic?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule reference-type

		// Content changing function(s) associated with production(s) of syntax rule reference-type

		//
		// Content changing function associated with following production(s)
		// reference-type -> class-type

		//

		public void change(class_type p_class_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_reference_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_class_type = p_class_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// reference-type -> interface-type

		//

		public void change(interface_type p_interface_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_reference_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_type = p_interface_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// reference-type -> array-type

		//

		public void change(array_type p_array_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_reference_type_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_array_type = p_array_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// reference-type -> delegate-type

		//

		public void change(delegate_type p_delegate_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_reference_type_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_type = p_delegate_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// reference-type -> dynamic

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_reference_type_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_dynamic = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule reference-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_class_type != null) && m_class_type.checkInclusion (element) ||
				(m_interface_type != null) && m_interface_type.checkInclusion (element) ||
				(m_array_type != null) && m_array_type.checkInclusion (element) ||
				(m_delegate_type != null) && m_delegate_type.checkInclusion (element) ||
				(m_dynamic != null) && m_dynamic.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule reference-type

		//
		// emit production tree node associated with any production of syntax rule reference-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_reference_type_1:
					// emit syntax tree node associated with production
					// reference-type: class-type

					s += m_class_type.Emit (depth - 1);
				break;
				case production_kind.g_reference_type_2:
					// emit syntax tree node associated with production
					// reference-type: interface-type

					s += m_interface_type.Emit (depth - 1);
				break;
				case production_kind.g_reference_type_3:
					// emit syntax tree node associated with production
					// reference-type: array-type

					s += m_array_type.Emit (depth - 1);
				break;
				case production_kind.g_reference_type_4:
					// emit syntax tree node associated with production
					// reference-type: delegate-type

					s += m_delegate_type.Emit (depth - 1);
				break;
				case production_kind.g_reference_type_5:
					// emit syntax tree node associated with production
					// reference-type: dynamic

					s += m_dynamic.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule reference-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "reference_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_reference_type_1:
					// emit syntax tree node associated with production
					// reference-type: class-type

					s += m_class_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_reference_type_2:
					// emit syntax tree node associated with production
					// reference-type: interface-type

					s += m_interface_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_reference_type_3:
					// emit syntax tree node associated with production
					// reference-type: array-type

					s += m_array_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_reference_type_4:
					// emit syntax tree node associated with production
					// reference-type: delegate-type

					s += m_delegate_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_reference_type_5:
					// emit syntax tree node associated with production
					// reference-type: dynamic

					s += "dynamic";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule reference-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule reference-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			reference_type.production_kind kind = (reference_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case reference_type.production_kind.g_reference_type_1:
					// traverse syntax tree node associated with production
					// reference-type: class-type

						m_class_type.Visit (visitor, appData);
				break;
				case reference_type.production_kind.g_reference_type_2:
					// traverse syntax tree node associated with production
					// reference-type: interface-type

						m_interface_type.Visit (visitor, appData);
				break;
				case reference_type.production_kind.g_reference_type_3:
					// traverse syntax tree node associated with production
					// reference-type: array-type

						m_array_type.Visit (visitor, appData);
				break;
				case reference_type.production_kind.g_reference_type_4:
					// traverse syntax tree node associated with production
					// reference-type: delegate-type

						m_delegate_type.Visit (visitor, appData);
				break;
				case reference_type.production_kind.g_reference_type_5:
					// traverse syntax tree node associated with production
					// reference-type: dynamic

						m_dynamic.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_class_type?.reparent (this);
			m_interface_type?.reparent (this);
			m_array_type?.reparent (this);
			m_delegate_type?.reparent (this);
			m_dynamic?.reparent (this);
		}

		//
		// initialize object associated with syntax rule reference-type
		//

		public void _init ()
		{
			m_class_type = null;
			m_interface_type = null;
			m_array_type = null;
			m_delegate_type = null;
			m_dynamic = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule reference-type

		// counter of all nodes associated with syntax rule reference-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule reference-type
		[DataMember (Name = "m_class_type")] public class_type m_class_type { get; private set; }
		[DataMember (Name = "m_interface_type")] public interface_type m_interface_type { get; private set; }
		[DataMember (Name = "m_array_type")] public array_type m_array_type { get; private set; }
		[DataMember (Name = "m_delegate_type")] public delegate_type m_delegate_type { get; private set; }
		[DataMember (Name = "m_dynamic")] public SyntaxTreeToken m_dynamic { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule reference-type

		// delegate function (callback) prototype associated with syntax rule reference-type
		public delegate bool reference_type_Callback (SyntaxTreeCallbackReason reason, reference_type.production_kind kind, reference_type p_reference_type);

		// event associated with syntax rule reference-type
		public event reference_type_Callback reference_type_Event;

		// event trigger associated with syntax rule reference-type
		public bool Raise_reference_type_Event (SyntaxTreeCallbackReason reason, reference_type.production_kind kind, reference_type p_reference_type)
		{
			bool? status = reference_type_Event?.Invoke (reason, kind, p_reference_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule reference-type
		//
		// traverse syntax tree node associated with any production of syntax rule reference-type
		//

		public void Traverse (reference_type p_reference_type)
		{
			if (p_reference_type.isLocked())
				return;
			p_reference_type.dolock();
			reference_type.production_kind kind = (reference_type.production_kind) p_reference_type.kind;
			p_reference_type.turn_reset ();
			if (Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_reference_type))
			switch (kind)
			{
				case reference_type.production_kind.g_reference_type_1:
					// traverse syntax tree node associated with production
					// reference-type: class-type

					if (Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type))
						Traverse (p_reference_type.m_class_type);
					p_reference_type.turn_inc ();
					Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type);
				break;
				case reference_type.production_kind.g_reference_type_2:
					// traverse syntax tree node associated with production
					// reference-type: interface-type

					if (Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type))
						Traverse (p_reference_type.m_interface_type);
					p_reference_type.turn_inc ();
					Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type);
				break;
				case reference_type.production_kind.g_reference_type_3:
					// traverse syntax tree node associated with production
					// reference-type: array-type

					if (Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type))
						Traverse (p_reference_type.m_array_type);
					p_reference_type.turn_inc ();
					Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type);
				break;
				case reference_type.production_kind.g_reference_type_4:
					// traverse syntax tree node associated with production
					// reference-type: delegate-type

					if (Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type))
						Traverse (p_reference_type.m_delegate_type);
					p_reference_type.turn_inc ();
					Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_reference_type);
				break;
				case reference_type.production_kind.g_reference_type_5:
					// traverse syntax tree node associated with production
					// reference-type: dynamic

				break;
			}
			Raise_reference_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_reference_type);
			p_reference_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule reference-type
		//

		public void TraverseCommon (reference_type p_reference_type)
		{
			reference_type.production_kind kind = (reference_type.production_kind) p_reference_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_reference_type))
			switch (kind)
			{
				case reference_type.production_kind.g_reference_type_1:
					// traverse syntax tree node associated with production
					// reference-type: class-type

						TraverseCommon (p_reference_type.m_class_type);
				break;
				case reference_type.production_kind.g_reference_type_2:
					// traverse syntax tree node associated with production
					// reference-type: interface-type

						TraverseCommon (p_reference_type.m_interface_type);
				break;
				case reference_type.production_kind.g_reference_type_3:
					// traverse syntax tree node associated with production
					// reference-type: array-type

						TraverseCommon (p_reference_type.m_array_type);
				break;
				case reference_type.production_kind.g_reference_type_4:
					// traverse syntax tree node associated with production
					// reference-type: delegate-type

						TraverseCommon (p_reference_type.m_delegate_type);
				break;
				case reference_type.production_kind.g_reference_type_5:
					// traverse syntax tree node associated with production
					// reference-type: dynamic

						TraverseCommon (p_reference_type.m_dynamic);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_reference_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule reference-type

		//
		// create syntax tree node associated with production
		// reference-type: class-type

		//

		public reference_type reference_type_1 (class_type p_class_type)
		{
			reference_type p_reference_type_ref = new reference_type(p_class_type);
			p_class_type.parent = p_reference_type_ref;
			Raise_reference_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, reference_type.production_kind.g_reference_type_1, p_reference_type_ref);
			return p_reference_type_ref;
		}

		//
		// create syntax tree node associated with production
		// reference-type: interface-type

		//

		public reference_type reference_type_2 (interface_type p_interface_type)
		{
			reference_type p_reference_type_ref = new reference_type(p_interface_type);
			p_interface_type.parent = p_reference_type_ref;
			Raise_reference_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, reference_type.production_kind.g_reference_type_2, p_reference_type_ref);
			return p_reference_type_ref;
		}

		//
		// create syntax tree node associated with production
		// reference-type: array-type

		//

		public reference_type reference_type_3 (array_type p_array_type)
		{
			reference_type p_reference_type_ref = new reference_type(p_array_type);
			p_array_type.parent = p_reference_type_ref;
			Raise_reference_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, reference_type.production_kind.g_reference_type_3, p_reference_type_ref);
			return p_reference_type_ref;
		}

		//
		// create syntax tree node associated with production
		// reference-type: delegate-type

		//

		public reference_type reference_type_4 (delegate_type p_delegate_type)
		{
			reference_type p_reference_type_ref = new reference_type(p_delegate_type);
			p_delegate_type.parent = p_reference_type_ref;
			Raise_reference_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, reference_type.production_kind.g_reference_type_4, p_reference_type_ref);
			return p_reference_type_ref;
		}

		//
		// create syntax tree node associated with production
		// reference-type: dynamic

		//

		public reference_type reference_type_5 (SyntaxTreeToken p_token)
		{
			reference_type p_reference_type_ref = new reference_type(p_token);
			p_token.parent = p_reference_type_ref;
			Raise_reference_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, reference_type.production_kind.g_reference_type_5, p_reference_type_ref);
			return p_reference_type_ref;
		}
		#endregion
	};
}
