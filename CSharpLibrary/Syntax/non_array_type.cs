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
	// class associated with syntax rule non-array-type
	//

	[DataContract]
	public class	non_array_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule non-array-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule non-array-type
		{
			g_non_array_type_1 = 1,	// value-type

			g_non_array_type_2 = 2,	// class-type

			g_non_array_type_3 = 3,	// interface-type

			g_non_array_type_4 = 4,	// delegate-type

			g_non_array_type_5 = 5,	// dynamic

			g_non_array_type_6 = 6,	// type-parameter

			g_non_array_type_7 = 7,	// pointer-type

		};
		#endregion
		#region production markers associated with the syntax rule non-array-type

		// markers associated with production: non-array-type -> value-type

		public enum production_marker_1 : ushort
		{
			m_value_type,
			final
		};

		// markers associated with production: non-array-type -> class-type

		public enum production_marker_2 : ushort
		{
			m_class_type,
			final
		};

		// markers associated with production: non-array-type -> interface-type

		public enum production_marker_3 : ushort
		{
			m_interface_type,
			final
		};

		// markers associated with production: non-array-type -> delegate-type

		public enum production_marker_4 : ushort
		{
			m_delegate_type,
			final
		};

		// markers associated with production: non-array-type -> dynamic

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: non-array-type -> type-parameter

		public enum production_marker_6 : ushort
		{
			m_type_parameter,
			final
		};

		// markers associated with production: non-array-type -> pointer-type

		public enum production_marker_7 : ushort
		{
			m_pointer_type,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule non-array-type

		// Constructor declaration(s) associated with production(s) of syntax rule non-array-type

		//
		// Constructor associated with the following production(s)
		// non-array-type -> value-type

		//

		public non_array_type (value_type p_value_type) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_value_type = p_value_type;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> class-type

		//

		public non_array_type (class_type p_class_type) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_class_type = p_class_type;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> interface-type

		//

		public non_array_type (interface_type p_interface_type) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_type = p_interface_type;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> delegate-type

		//

		public non_array_type (delegate_type p_delegate_type) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_type = p_delegate_type;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> dynamic

		//

		public non_array_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_dynamic = p_token;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> type-parameter

		//

		public non_array_type (type_parameter p_type_parameter) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_type_parameter = p_type_parameter;
		}

		//
		// Constructor associated with the following production(s)
		// non-array-type -> pointer-type

		//

		public non_array_type (pointer_type p_pointer_type) : base ((uint) ProductionID._non_array_type_ID, (uint) production_kind.g_non_array_type_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pointer_type = p_pointer_type;
		}

		public non_array_type () { }

		// Copy constructor

		public non_array_type (non_array_type p_non_array_type) : base (p_non_array_type.id, p_non_array_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_non_array_type.appInfo;
			switch ((production_kind) p_non_array_type.kind)
			{
				case production_kind.g_non_array_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_value_type = (p_non_array_type.m_value_type != null) ? new value_type (p_non_array_type.m_value_type) : null) != null) m_value_type.parent = this;
					break;
				case production_kind.g_non_array_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class_type = (p_non_array_type.m_class_type != null) ? new class_type (p_non_array_type.m_class_type) : null) != null) m_class_type.parent = this;
					break;
				case production_kind.g_non_array_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_type = (p_non_array_type.m_interface_type != null) ? new interface_type (p_non_array_type.m_interface_type) : null) != null) m_interface_type.parent = this;
					break;
				case production_kind.g_non_array_type_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_type = (p_non_array_type.m_delegate_type != null) ? new delegate_type (p_non_array_type.m_delegate_type) : null) != null) m_delegate_type.parent = this;
					break;
				case production_kind.g_non_array_type_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_dynamic = (p_non_array_type.m_dynamic != null) ? new SyntaxTreeToken (p_non_array_type.m_dynamic) : null) != null) m_dynamic.parent = this;
					break;
				case production_kind.g_non_array_type_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_type_parameter = (p_non_array_type.m_type_parameter != null) ? new type_parameter (p_non_array_type.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					break;
				case production_kind.g_non_array_type_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pointer_type = (p_non_array_type.m_pointer_type != null) ? new pointer_type (p_non_array_type.m_pointer_type) : null) != null) m_pointer_type.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "non_array_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new non_array_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_value_type?.Dispose ();
			m_class_type?.Dispose ();
			m_interface_type?.Dispose ();
			m_delegate_type?.Dispose ();
			m_dynamic?.Dispose ();
			m_type_parameter?.Dispose ();
			m_pointer_type?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule non-array-type

		// Content changing function(s) associated with production(s) of syntax rule non-array-type

		//
		// Content changing function associated with following production(s)
		// non-array-type -> value-type

		//

		public void change(value_type p_value_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_value_type = p_value_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> class-type

		//

		public void change(class_type p_class_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_class_type = p_class_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> interface-type

		//

		public void change(interface_type p_interface_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_type = p_interface_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> delegate-type

		//

		public void change(delegate_type p_delegate_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_type = p_delegate_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> dynamic

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_dynamic = p_token;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> type-parameter

		//

		public void change(type_parameter p_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_type_parameter = p_type_parameter;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// non-array-type -> pointer-type

		//

		public void change(pointer_type p_pointer_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_non_array_type_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pointer_type = p_pointer_type;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule non-array-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_value_type != null) && m_value_type.checkInclusion (element) ||
				(m_class_type != null) && m_class_type.checkInclusion (element) ||
				(m_interface_type != null) && m_interface_type.checkInclusion (element) ||
				(m_delegate_type != null) && m_delegate_type.checkInclusion (element) ||
				(m_dynamic != null) && m_dynamic.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				(m_pointer_type != null) && m_pointer_type.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule non-array-type

		//
		// emit production tree node associated with any production of syntax rule non-array-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_non_array_type_1:
					// emit syntax tree node associated with production
					// non-array-type: value-type

					s += m_value_type.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_2:
					// emit syntax tree node associated with production
					// non-array-type: class-type

					s += m_class_type.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_3:
					// emit syntax tree node associated with production
					// non-array-type: interface-type

					s += m_interface_type.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_4:
					// emit syntax tree node associated with production
					// non-array-type: delegate-type

					s += m_delegate_type.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_5:
					// emit syntax tree node associated with production
					// non-array-type: dynamic

					s += m_dynamic.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_6:
					// emit syntax tree node associated with production
					// non-array-type: type-parameter

					s += m_type_parameter.Emit (depth - 1);
				break;
				case production_kind.g_non_array_type_7:
					// emit syntax tree node associated with production
					// non-array-type: pointer-type

					s += m_pointer_type.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule non-array-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "non_array_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_non_array_type_1:
					// emit syntax tree node associated with production
					// non-array-type: value-type

					s += m_value_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_array_type_2:
					// emit syntax tree node associated with production
					// non-array-type: class-type

					s += m_class_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_array_type_3:
					// emit syntax tree node associated with production
					// non-array-type: interface-type

					s += m_interface_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_array_type_4:
					// emit syntax tree node associated with production
					// non-array-type: delegate-type

					s += m_delegate_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_array_type_5:
					// emit syntax tree node associated with production
					// non-array-type: dynamic

					s += "dynamic";
				break;
				case production_kind.g_non_array_type_6:
					// emit syntax tree node associated with production
					// non-array-type: type-parameter

					s += m_type_parameter.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_non_array_type_7:
					// emit syntax tree node associated with production
					// non-array-type: pointer-type

					s += m_pointer_type.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule non-array-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule non-array-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			non_array_type.production_kind kind = (non_array_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case non_array_type.production_kind.g_non_array_type_1:
					// traverse syntax tree node associated with production
					// non-array-type: value-type

						m_value_type.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_2:
					// traverse syntax tree node associated with production
					// non-array-type: class-type

						m_class_type.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_3:
					// traverse syntax tree node associated with production
					// non-array-type: interface-type

						m_interface_type.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_4:
					// traverse syntax tree node associated with production
					// non-array-type: delegate-type

						m_delegate_type.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_5:
					// traverse syntax tree node associated with production
					// non-array-type: dynamic

						m_dynamic.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_6:
					// traverse syntax tree node associated with production
					// non-array-type: type-parameter

						m_type_parameter.Visit (visitor, appData);
				break;
				case non_array_type.production_kind.g_non_array_type_7:
					// traverse syntax tree node associated with production
					// non-array-type: pointer-type

						m_pointer_type.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_value_type?.reparent (this);
			m_class_type?.reparent (this);
			m_interface_type?.reparent (this);
			m_delegate_type?.reparent (this);
			m_dynamic?.reparent (this);
			m_type_parameter?.reparent (this);
			m_pointer_type?.reparent (this);
		}

		//
		// initialize object associated with syntax rule non-array-type
		//

		public void _init ()
		{
			m_value_type = null;
			m_class_type = null;
			m_interface_type = null;
			m_delegate_type = null;
			m_dynamic = null;
			m_type_parameter = null;
			m_pointer_type = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule non-array-type

		// counter of all nodes associated with syntax rule non-array-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule non-array-type
		[DataMember (Name = "m_value_type")] public value_type m_value_type { get; private set; }
		[DataMember (Name = "m_class_type")] public class_type m_class_type { get; private set; }
		[DataMember (Name = "m_interface_type")] public interface_type m_interface_type { get; private set; }
		[DataMember (Name = "m_delegate_type")] public delegate_type m_delegate_type { get; private set; }
		[DataMember (Name = "m_dynamic")] public SyntaxTreeToken m_dynamic { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		[DataMember (Name = "m_pointer_type")] public pointer_type m_pointer_type { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule non-array-type

		// delegate function (callback) prototype associated with syntax rule non-array-type
		public delegate bool non_array_type_Callback (SyntaxTreeCallbackReason reason, non_array_type.production_kind kind, non_array_type p_non_array_type);

		// event associated with syntax rule non-array-type
		public event non_array_type_Callback non_array_type_Event;

		// event trigger associated with syntax rule non-array-type
		public bool Raise_non_array_type_Event (SyntaxTreeCallbackReason reason, non_array_type.production_kind kind, non_array_type p_non_array_type)
		{
			bool? status = non_array_type_Event?.Invoke (reason, kind, p_non_array_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule non-array-type
		//
		// traverse syntax tree node associated with any production of syntax rule non-array-type
		//

		public void Traverse (non_array_type p_non_array_type)
		{
			if (p_non_array_type.isLocked())
				return;
			p_non_array_type.dolock();
			non_array_type.production_kind kind = (non_array_type.production_kind) p_non_array_type.kind;
			p_non_array_type.turn_reset ();
			if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_non_array_type))
			switch (kind)
			{
				case non_array_type.production_kind.g_non_array_type_1:
					// traverse syntax tree node associated with production
					// non-array-type: value-type

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_value_type);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
				case non_array_type.production_kind.g_non_array_type_2:
					// traverse syntax tree node associated with production
					// non-array-type: class-type

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_class_type);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
				case non_array_type.production_kind.g_non_array_type_3:
					// traverse syntax tree node associated with production
					// non-array-type: interface-type

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_interface_type);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
				case non_array_type.production_kind.g_non_array_type_4:
					// traverse syntax tree node associated with production
					// non-array-type: delegate-type

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_delegate_type);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
				case non_array_type.production_kind.g_non_array_type_5:
					// traverse syntax tree node associated with production
					// non-array-type: dynamic

				break;
				case non_array_type.production_kind.g_non_array_type_6:
					// traverse syntax tree node associated with production
					// non-array-type: type-parameter

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_type_parameter);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
				case non_array_type.production_kind.g_non_array_type_7:
					// traverse syntax tree node associated with production
					// non-array-type: pointer-type

					if (Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type))
						Traverse (p_non_array_type.m_pointer_type);
					p_non_array_type.turn_inc ();
					Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_non_array_type);
				break;
			}
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_non_array_type);
			p_non_array_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule non-array-type
		//

		public void TraverseCommon (non_array_type p_non_array_type)
		{
			non_array_type.production_kind kind = (non_array_type.production_kind) p_non_array_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_non_array_type))
			switch (kind)
			{
				case non_array_type.production_kind.g_non_array_type_1:
					// traverse syntax tree node associated with production
					// non-array-type: value-type

						TraverseCommon (p_non_array_type.m_value_type);
				break;
				case non_array_type.production_kind.g_non_array_type_2:
					// traverse syntax tree node associated with production
					// non-array-type: class-type

						TraverseCommon (p_non_array_type.m_class_type);
				break;
				case non_array_type.production_kind.g_non_array_type_3:
					// traverse syntax tree node associated with production
					// non-array-type: interface-type

						TraverseCommon (p_non_array_type.m_interface_type);
				break;
				case non_array_type.production_kind.g_non_array_type_4:
					// traverse syntax tree node associated with production
					// non-array-type: delegate-type

						TraverseCommon (p_non_array_type.m_delegate_type);
				break;
				case non_array_type.production_kind.g_non_array_type_5:
					// traverse syntax tree node associated with production
					// non-array-type: dynamic

						TraverseCommon (p_non_array_type.m_dynamic);
				break;
				case non_array_type.production_kind.g_non_array_type_6:
					// traverse syntax tree node associated with production
					// non-array-type: type-parameter

						TraverseCommon (p_non_array_type.m_type_parameter);
				break;
				case non_array_type.production_kind.g_non_array_type_7:
					// traverse syntax tree node associated with production
					// non-array-type: pointer-type

						TraverseCommon (p_non_array_type.m_pointer_type);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_non_array_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule non-array-type

		//
		// create syntax tree node associated with production
		// non-array-type: value-type

		//

		public non_array_type non_array_type_1 (value_type p_value_type)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_value_type);
			p_value_type.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_1, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: class-type

		//

		public non_array_type non_array_type_2 (class_type p_class_type)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_class_type);
			p_class_type.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_2, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: interface-type

		//

		public non_array_type non_array_type_3 (interface_type p_interface_type)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_interface_type);
			p_interface_type.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_3, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: delegate-type

		//

		public non_array_type non_array_type_4 (delegate_type p_delegate_type)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_delegate_type);
			p_delegate_type.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_4, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: dynamic

		//

		public non_array_type non_array_type_5 (SyntaxTreeToken p_token)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_token);
			p_token.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_5, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: type-parameter

		//

		public non_array_type non_array_type_6 (type_parameter p_type_parameter)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_type_parameter);
			p_type_parameter.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_6, p_non_array_type_ref);
			return p_non_array_type_ref;
		}

		//
		// create syntax tree node associated with production
		// non-array-type: pointer-type

		//

		public non_array_type non_array_type_7 (pointer_type p_pointer_type)
		{
			non_array_type p_non_array_type_ref = new non_array_type(p_pointer_type);
			p_pointer_type.parent = p_non_array_type_ref;
			Raise_non_array_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, non_array_type.production_kind.g_non_array_type_7, p_non_array_type_ref);
			return p_non_array_type_ref;
		}
		#endregion
	};
}
