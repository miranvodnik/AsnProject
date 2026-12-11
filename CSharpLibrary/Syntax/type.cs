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
	// class associated with syntax rule type
	//

	[DataContract]
	public class	type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type
		{
			g_type_1 = 1,	// reference-type

			g_type_2 = 2,	// value-type

			g_type_3 = 3,	// type-parameter

			g_type_4 = 4,	// nullable-type

			g_type_5 = 5,	// pointer-type

		};
		#endregion
		#region production markers associated with the syntax rule type

		// markers associated with production: type -> reference-type

		public enum production_marker_1 : ushort
		{
			m_reference_type,
			final
		};

		// markers associated with production: type -> value-type

		public enum production_marker_2 : ushort
		{
			m_value_type,
			final
		};

		// markers associated with production: type -> type-parameter

		public enum production_marker_3 : ushort
		{
			m_type_parameter,
			final
		};

		// markers associated with production: type -> nullable-type

		public enum production_marker_4 : ushort
		{
			m_nullable_type,
			final
		};

		// markers associated with production: type -> pointer-type

		public enum production_marker_5 : ushort
		{
			m_pointer_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type

		// Constructor declaration(s) associated with production(s) of syntax rule type

		//
		// Constructor associated with the following production(s)
		// type -> reference-type

		//

		public type (reference_type p_reference_type) : base ((uint) ProductionID._type_ID, (uint) production_kind.g_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_reference_type = p_reference_type;
		}

		//
		// Constructor associated with the following production(s)
		// type -> value-type

		//

		public type (value_type p_value_type) : base ((uint) ProductionID._type_ID, (uint) production_kind.g_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_value_type = p_value_type;
		}

		//
		// Constructor associated with the following production(s)
		// type -> type-parameter

		//

		public type (type_parameter p_type_parameter) : base ((uint) ProductionID._type_ID, (uint) production_kind.g_type_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameter = p_type_parameter;
		}

		//
		// Constructor associated with the following production(s)
		// type -> nullable-type

		//

		public type (nullable_type p_nullable_type) : base ((uint) ProductionID._type_ID, (uint) production_kind.g_type_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_nullable_type = p_nullable_type;
		}

		//
		// Constructor associated with the following production(s)
		// type -> pointer-type

		//

		public type (pointer_type p_pointer_type) : base ((uint) ProductionID._type_ID, (uint) production_kind.g_type_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pointer_type = p_pointer_type;
		}

		public type () { }

		// Copy constructor

		public type (type p_type) : base (p_type.id, p_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type.appInfo;
			switch ((production_kind) p_type.kind)
			{
				case production_kind.g_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_reference_type = (p_type.m_reference_type != null) ? new reference_type (p_type.m_reference_type) : null) != null) m_reference_type.parent = this;
					break;
				case production_kind.g_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_value_type = (p_type.m_value_type != null) ? new value_type (p_type.m_value_type) : null) != null) m_value_type.parent = this;
					break;
				case production_kind.g_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameter = (p_type.m_type_parameter != null) ? new type_parameter (p_type.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					break;
				case production_kind.g_type_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_nullable_type = (p_type.m_nullable_type != null) ? new nullable_type (p_type.m_nullable_type) : null) != null) m_nullable_type.parent = this;
					break;
				case production_kind.g_type_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pointer_type = (p_type.m_pointer_type != null) ? new pointer_type (p_type.m_pointer_type) : null) != null) m_pointer_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_reference_type?.Dispose ();
			m_value_type?.Dispose ();
			m_type_parameter?.Dispose ();
			m_nullable_type?.Dispose ();
			m_pointer_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type

		// Content changing function(s) associated with production(s) of syntax rule type

		//
		// Content changing function associated with following production(s)
		// type -> reference-type

		//

		public void change(reference_type p_reference_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_reference_type = p_reference_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type -> value-type

		//

		public void change(value_type p_value_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_value_type = p_value_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type -> type-parameter

		//

		public void change(type_parameter p_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameter = p_type_parameter;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type -> nullable-type

		//

		public void change(nullable_type p_nullable_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_nullable_type = p_nullable_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type -> pointer-type

		//

		public void change(pointer_type p_pointer_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pointer_type = p_pointer_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_reference_type != null) && m_reference_type.checkInclusion (element) ||
				(m_value_type != null) && m_value_type.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				(m_nullable_type != null) && m_nullable_type.checkInclusion (element) ||
				(m_pointer_type != null) && m_pointer_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type

		//
		// emit production tree node associated with any production of syntax rule type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_1:
					// emit syntax tree node associated with production
					// type: reference-type

					s += m_reference_type.Emit (depth - 1);
				break;
				case production_kind.g_type_2:
					// emit syntax tree node associated with production
					// type: value-type

					s += m_value_type.Emit (depth - 1);
				break;
				case production_kind.g_type_3:
					// emit syntax tree node associated with production
					// type: type-parameter

					s += m_type_parameter.Emit (depth - 1);
				break;
				case production_kind.g_type_4:
					// emit syntax tree node associated with production
					// type: nullable-type

					s += m_nullable_type.Emit (depth - 1);
				break;
				case production_kind.g_type_5:
					// emit syntax tree node associated with production
					// type: pointer-type

					s += m_pointer_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_1:
					// emit syntax tree node associated with production
					// type: reference-type

					s += m_reference_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_2:
					// emit syntax tree node associated with production
					// type: value-type

					s += m_value_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_3:
					// emit syntax tree node associated with production
					// type: type-parameter

					s += m_type_parameter.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_4:
					// emit syntax tree node associated with production
					// type: nullable-type

					s += m_nullable_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_5:
					// emit syntax tree node associated with production
					// type: pointer-type

					s += m_pointer_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type.production_kind kind = (type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type.production_kind.g_type_1:
					// traverse syntax tree node associated with production
					// type: reference-type

						m_reference_type.Visit (visitor, appData);
				break;
				case type.production_kind.g_type_2:
					// traverse syntax tree node associated with production
					// type: value-type

						m_value_type.Visit (visitor, appData);
				break;
				case type.production_kind.g_type_3:
					// traverse syntax tree node associated with production
					// type: type-parameter

						m_type_parameter.Visit (visitor, appData);
				break;
				case type.production_kind.g_type_4:
					// traverse syntax tree node associated with production
					// type: nullable-type

						m_nullable_type.Visit (visitor, appData);
				break;
				case type.production_kind.g_type_5:
					// traverse syntax tree node associated with production
					// type: pointer-type

						m_pointer_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_reference_type?.reparent (this);
			m_value_type?.reparent (this);
			m_type_parameter?.reparent (this);
			m_nullable_type?.reparent (this);
			m_pointer_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type
		//

		public void _init ()
		{
			m_reference_type = null;
			m_value_type = null;
			m_type_parameter = null;
			m_nullable_type = null;
			m_pointer_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type

		// counter of all nodes associated with syntax rule type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type
		[DataMember (Name = "m_reference_type")] public reference_type m_reference_type { get; private set; }
		[DataMember (Name = "m_value_type")] public value_type m_value_type { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		[DataMember (Name = "m_nullable_type")] public nullable_type m_nullable_type { get; private set; }
		[DataMember (Name = "m_pointer_type")] public pointer_type m_pointer_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type

		// delegate function (callback) prototype associated with syntax rule type
		public delegate bool type_Callback (SyntaxTreeCallbackReason reason, type.production_kind kind, type p_type);

		// event associated with syntax rule type
		public event type_Callback type_Event;

		// event trigger associated with syntax rule type
		public bool Raise_type_Event (SyntaxTreeCallbackReason reason, type.production_kind kind, type p_type)
		{
			bool? status = type_Event?.Invoke (reason, kind, p_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type
		//
		// traverse syntax tree node associated with any production of syntax rule type
		//

		public void Traverse (type p_type)
		{
			if (p_type.isLocked())
				return;
			p_type.dolock();
			type.production_kind kind = (type.production_kind) p_type.kind;
			p_type.turn_reset ();
			if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type))
			switch (kind)
			{
				case type.production_kind.g_type_1:
					// traverse syntax tree node associated with production
					// type: reference-type

					if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type))
						Traverse (p_type.m_reference_type);
					p_type.turn_inc ();
					Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type);
				break;
				case type.production_kind.g_type_2:
					// traverse syntax tree node associated with production
					// type: value-type

					if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type))
						Traverse (p_type.m_value_type);
					p_type.turn_inc ();
					Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type);
				break;
				case type.production_kind.g_type_3:
					// traverse syntax tree node associated with production
					// type: type-parameter

					if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type))
						Traverse (p_type.m_type_parameter);
					p_type.turn_inc ();
					Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type);
				break;
				case type.production_kind.g_type_4:
					// traverse syntax tree node associated with production
					// type: nullable-type

					if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type))
						Traverse (p_type.m_nullable_type);
					p_type.turn_inc ();
					Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type);
				break;
				case type.production_kind.g_type_5:
					// traverse syntax tree node associated with production
					// type: pointer-type

					if (Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type))
						Traverse (p_type.m_pointer_type);
					p_type.turn_inc ();
					Raise_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type);
				break;
			}
			Raise_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type);
			p_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type
		//

		public void TraverseCommon (type p_type)
		{
			type.production_kind kind = (type.production_kind) p_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type))
			switch (kind)
			{
				case type.production_kind.g_type_1:
					// traverse syntax tree node associated with production
					// type: reference-type

						TraverseCommon (p_type.m_reference_type);
				break;
				case type.production_kind.g_type_2:
					// traverse syntax tree node associated with production
					// type: value-type

						TraverseCommon (p_type.m_value_type);
				break;
				case type.production_kind.g_type_3:
					// traverse syntax tree node associated with production
					// type: type-parameter

						TraverseCommon (p_type.m_type_parameter);
				break;
				case type.production_kind.g_type_4:
					// traverse syntax tree node associated with production
					// type: nullable-type

						TraverseCommon (p_type.m_nullable_type);
				break;
				case type.production_kind.g_type_5:
					// traverse syntax tree node associated with production
					// type: pointer-type

						TraverseCommon (p_type.m_pointer_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type

		//
		// create syntax tree node associated with production
		// type: reference-type

		//

		public type type_1 (reference_type p_reference_type)
		{
			type p_type_ref = new type(p_reference_type);
			p_reference_type.parent = p_type_ref;
			Raise_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type.production_kind.g_type_1, p_type_ref);
			return p_type_ref;
		}

		//
		// create syntax tree node associated with production
		// type: value-type

		//

		public type type_2 (value_type p_value_type)
		{
			type p_type_ref = new type(p_value_type);
			p_value_type.parent = p_type_ref;
			Raise_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type.production_kind.g_type_2, p_type_ref);
			return p_type_ref;
		}

		//
		// create syntax tree node associated with production
		// type: type-parameter

		//

		public type type_3 (type_parameter p_type_parameter)
		{
			type p_type_ref = new type(p_type_parameter);
			p_type_parameter.parent = p_type_ref;
			Raise_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type.production_kind.g_type_3, p_type_ref);
			return p_type_ref;
		}

		//
		// create syntax tree node associated with production
		// type: nullable-type

		//

		public type type_4 (nullable_type p_nullable_type)
		{
			type p_type_ref = new type(p_nullable_type);
			p_nullable_type.parent = p_type_ref;
			Raise_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type.production_kind.g_type_4, p_type_ref);
			return p_type_ref;
		}

		//
		// create syntax tree node associated with production
		// type: pointer-type

		//

		public type type_5 (pointer_type p_pointer_type)
		{
			type p_type_ref = new type(p_pointer_type);
			p_pointer_type.parent = p_type_ref;
			Raise_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type.production_kind.g_type_5, p_type_ref);
			return p_type_ref;
		}
		#endregion
	};
}
