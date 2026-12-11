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
	// class associated with syntax rule type-declaration
	//

	[DataContract]
	public class	type_declaration : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-declaration
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-declaration
		{
			g_type_declaration_1 = 1,	// class-declaration

			g_type_declaration_2 = 2,	// struct-declaration

			g_type_declaration_3 = 3,	// interface-declaration

			g_type_declaration_4 = 4,	// enum-declaration

			g_type_declaration_5 = 5,	// delegate-declaration

		};
		#endregion
		#region production markers associated with the syntax rule type-declaration

		// markers associated with production: type-declaration -> class-declaration

		public enum production_marker_1 : ushort
		{
			m_class_declaration,
			final
		};

		// markers associated with production: type-declaration -> struct-declaration

		public enum production_marker_2 : ushort
		{
			m_struct_declaration,
			final
		};

		// markers associated with production: type-declaration -> interface-declaration

		public enum production_marker_3 : ushort
		{
			m_interface_declaration,
			final
		};

		// markers associated with production: type-declaration -> enum-declaration

		public enum production_marker_4 : ushort
		{
			m_enum_declaration,
			final
		};

		// markers associated with production: type-declaration -> delegate-declaration

		public enum production_marker_5 : ushort
		{
			m_delegate_declaration,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-declaration

		// Constructor declaration(s) associated with production(s) of syntax rule type-declaration

		//
		// Constructor associated with the following production(s)
		// type-declaration -> class-declaration

		//

		public type_declaration (class_declaration p_class_declaration) : base ((uint) ProductionID._type_declaration_ID, (uint) production_kind.g_type_declaration_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_class_declaration = p_class_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// type-declaration -> struct-declaration

		//

		public type_declaration (struct_declaration p_struct_declaration) : base ((uint) ProductionID._type_declaration_ID, (uint) production_kind.g_type_declaration_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_struct_declaration = p_struct_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// type-declaration -> interface-declaration

		//

		public type_declaration (interface_declaration p_interface_declaration) : base ((uint) ProductionID._type_declaration_ID, (uint) production_kind.g_type_declaration_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interface_declaration = p_interface_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// type-declaration -> enum-declaration

		//

		public type_declaration (enum_declaration p_enum_declaration) : base ((uint) ProductionID._type_declaration_ID, (uint) production_kind.g_type_declaration_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_enum_declaration = p_enum_declaration;
		}

		//
		// Constructor associated with the following production(s)
		// type-declaration -> delegate-declaration

		//

		public type_declaration (delegate_declaration p_delegate_declaration) : base ((uint) ProductionID._type_declaration_ID, (uint) production_kind.g_type_declaration_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_declaration = p_delegate_declaration;
		}

		public type_declaration () { }

		// Copy constructor

		public type_declaration (type_declaration p_type_declaration) : base (p_type_declaration.id, p_type_declaration.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_declaration.appInfo;
			switch ((production_kind) p_type_declaration.kind)
			{
				case production_kind.g_type_declaration_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_class_declaration = (p_type_declaration.m_class_declaration != null) ? new class_declaration (p_type_declaration.m_class_declaration) : null) != null) m_class_declaration.parent = this;
					break;
				case production_kind.g_type_declaration_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_struct_declaration = (p_type_declaration.m_struct_declaration != null) ? new struct_declaration (p_type_declaration.m_struct_declaration) : null) != null) m_struct_declaration.parent = this;
					break;
				case production_kind.g_type_declaration_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interface_declaration = (p_type_declaration.m_interface_declaration != null) ? new interface_declaration (p_type_declaration.m_interface_declaration) : null) != null) m_interface_declaration.parent = this;
					break;
				case production_kind.g_type_declaration_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_enum_declaration = (p_type_declaration.m_enum_declaration != null) ? new enum_declaration (p_type_declaration.m_enum_declaration) : null) != null) m_enum_declaration.parent = this;
					break;
				case production_kind.g_type_declaration_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_declaration = (p_type_declaration.m_delegate_declaration != null) ? new delegate_declaration (p_type_declaration.m_delegate_declaration) : null) != null) m_delegate_declaration.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_declaration" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_declaration (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_class_declaration?.Dispose ();
			m_struct_declaration?.Dispose ();
			m_interface_declaration?.Dispose ();
			m_enum_declaration?.Dispose ();
			m_delegate_declaration?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-declaration

		// Content changing function(s) associated with production(s) of syntax rule type-declaration

		//
		// Content changing function associated with following production(s)
		// type-declaration -> class-declaration

		//

		public void change(class_declaration p_class_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_declaration_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_class_declaration = p_class_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-declaration -> struct-declaration

		//

		public void change(struct_declaration p_struct_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_declaration_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_struct_declaration = p_struct_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-declaration -> interface-declaration

		//

		public void change(interface_declaration p_interface_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_declaration_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interface_declaration = p_interface_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-declaration -> enum-declaration

		//

		public void change(enum_declaration p_enum_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_declaration_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_enum_declaration = p_enum_declaration;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-declaration -> delegate-declaration

		//

		public void change(delegate_declaration p_delegate_declaration)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_declaration_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_declaration = p_delegate_declaration;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-declaration
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_class_declaration != null) && m_class_declaration.checkInclusion (element) ||
				(m_struct_declaration != null) && m_struct_declaration.checkInclusion (element) ||
				(m_interface_declaration != null) && m_interface_declaration.checkInclusion (element) ||
				(m_enum_declaration != null) && m_enum_declaration.checkInclusion (element) ||
				(m_delegate_declaration != null) && m_delegate_declaration.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-declaration

		//
		// emit production tree node associated with any production of syntax rule type-declaration
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_declaration_1:
					// emit syntax tree node associated with production
					// type-declaration: class-declaration

					s += m_class_declaration.Emit (depth - 1);
				break;
				case production_kind.g_type_declaration_2:
					// emit syntax tree node associated with production
					// type-declaration: struct-declaration

					s += m_struct_declaration.Emit (depth - 1);
				break;
				case production_kind.g_type_declaration_3:
					// emit syntax tree node associated with production
					// type-declaration: interface-declaration

					s += m_interface_declaration.Emit (depth - 1);
				break;
				case production_kind.g_type_declaration_4:
					// emit syntax tree node associated with production
					// type-declaration: enum-declaration

					s += m_enum_declaration.Emit (depth - 1);
				break;
				case production_kind.g_type_declaration_5:
					// emit syntax tree node associated with production
					// type-declaration: delegate-declaration

					s += m_delegate_declaration.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-declaration
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_declaration (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_declaration_1:
					// emit syntax tree node associated with production
					// type-declaration: class-declaration

					s += m_class_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_declaration_2:
					// emit syntax tree node associated with production
					// type-declaration: struct-declaration

					s += m_struct_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_declaration_3:
					// emit syntax tree node associated with production
					// type-declaration: interface-declaration

					s += m_interface_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_declaration_4:
					// emit syntax tree node associated with production
					// type-declaration: enum-declaration

					s += m_enum_declaration.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_declaration_5:
					// emit syntax tree node associated with production
					// type-declaration: delegate-declaration

					s += m_delegate_declaration.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-declaration

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-declaration with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_declaration.production_kind kind = (type_declaration.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_declaration.production_kind.g_type_declaration_1:
					// traverse syntax tree node associated with production
					// type-declaration: class-declaration

						m_class_declaration.Visit (visitor, appData);
				break;
				case type_declaration.production_kind.g_type_declaration_2:
					// traverse syntax tree node associated with production
					// type-declaration: struct-declaration

						m_struct_declaration.Visit (visitor, appData);
				break;
				case type_declaration.production_kind.g_type_declaration_3:
					// traverse syntax tree node associated with production
					// type-declaration: interface-declaration

						m_interface_declaration.Visit (visitor, appData);
				break;
				case type_declaration.production_kind.g_type_declaration_4:
					// traverse syntax tree node associated with production
					// type-declaration: enum-declaration

						m_enum_declaration.Visit (visitor, appData);
				break;
				case type_declaration.production_kind.g_type_declaration_5:
					// traverse syntax tree node associated with production
					// type-declaration: delegate-declaration

						m_delegate_declaration.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_class_declaration?.reparent (this);
			m_struct_declaration?.reparent (this);
			m_interface_declaration?.reparent (this);
			m_enum_declaration?.reparent (this);
			m_delegate_declaration?.reparent (this);
		}

		//
		// initialize object associated with syntax rule type-declaration
		//

		public void _init ()
		{
			m_class_declaration = null;
			m_struct_declaration = null;
			m_interface_declaration = null;
			m_enum_declaration = null;
			m_delegate_declaration = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-declaration

		// counter of all nodes associated with syntax rule type-declaration
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-declaration
		[DataMember (Name = "m_class_declaration")] public class_declaration m_class_declaration { get; private set; }
		[DataMember (Name = "m_struct_declaration")] public struct_declaration m_struct_declaration { get; private set; }
		[DataMember (Name = "m_interface_declaration")] public interface_declaration m_interface_declaration { get; private set; }
		[DataMember (Name = "m_enum_declaration")] public enum_declaration m_enum_declaration { get; private set; }
		[DataMember (Name = "m_delegate_declaration")] public delegate_declaration m_delegate_declaration { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-declaration

		// delegate function (callback) prototype associated with syntax rule type-declaration
		public delegate bool type_declaration_Callback (SyntaxTreeCallbackReason reason, type_declaration.production_kind kind, type_declaration p_type_declaration);

		// event associated with syntax rule type-declaration
		public event type_declaration_Callback type_declaration_Event;

		// event trigger associated with syntax rule type-declaration
		public bool Raise_type_declaration_Event (SyntaxTreeCallbackReason reason, type_declaration.production_kind kind, type_declaration p_type_declaration)
		{
			bool? status = type_declaration_Event?.Invoke (reason, kind, p_type_declaration);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-declaration
		//
		// traverse syntax tree node associated with any production of syntax rule type-declaration
		//

		public void Traverse (type_declaration p_type_declaration)
		{
			if (p_type_declaration.isLocked())
				return;
			p_type_declaration.dolock();
			type_declaration.production_kind kind = (type_declaration.production_kind) p_type_declaration.kind;
			p_type_declaration.turn_reset ();
			if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_declaration))
			switch (kind)
			{
				case type_declaration.production_kind.g_type_declaration_1:
					// traverse syntax tree node associated with production
					// type-declaration: class-declaration

					if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration))
						Traverse (p_type_declaration.m_class_declaration);
					p_type_declaration.turn_inc ();
					Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_2:
					// traverse syntax tree node associated with production
					// type-declaration: struct-declaration

					if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration))
						Traverse (p_type_declaration.m_struct_declaration);
					p_type_declaration.turn_inc ();
					Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_3:
					// traverse syntax tree node associated with production
					// type-declaration: interface-declaration

					if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration))
						Traverse (p_type_declaration.m_interface_declaration);
					p_type_declaration.turn_inc ();
					Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_4:
					// traverse syntax tree node associated with production
					// type-declaration: enum-declaration

					if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration))
						Traverse (p_type_declaration.m_enum_declaration);
					p_type_declaration.turn_inc ();
					Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_5:
					// traverse syntax tree node associated with production
					// type-declaration: delegate-declaration

					if (Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration))
						Traverse (p_type_declaration.m_delegate_declaration);
					p_type_declaration.turn_inc ();
					Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_declaration);
				break;
			}
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_declaration);
			p_type_declaration.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-declaration
		//

		public void TraverseCommon (type_declaration p_type_declaration)
		{
			type_declaration.production_kind kind = (type_declaration.production_kind) p_type_declaration.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_declaration))
			switch (kind)
			{
				case type_declaration.production_kind.g_type_declaration_1:
					// traverse syntax tree node associated with production
					// type-declaration: class-declaration

						TraverseCommon (p_type_declaration.m_class_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_2:
					// traverse syntax tree node associated with production
					// type-declaration: struct-declaration

						TraverseCommon (p_type_declaration.m_struct_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_3:
					// traverse syntax tree node associated with production
					// type-declaration: interface-declaration

						TraverseCommon (p_type_declaration.m_interface_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_4:
					// traverse syntax tree node associated with production
					// type-declaration: enum-declaration

						TraverseCommon (p_type_declaration.m_enum_declaration);
				break;
				case type_declaration.production_kind.g_type_declaration_5:
					// traverse syntax tree node associated with production
					// type-declaration: delegate-declaration

						TraverseCommon (p_type_declaration.m_delegate_declaration);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_declaration);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-declaration

		//
		// create syntax tree node associated with production
		// type-declaration: class-declaration

		//

		public type_declaration type_declaration_1 (class_declaration p_class_declaration)
		{
			type_declaration p_type_declaration_ref = new type_declaration(p_class_declaration);
			p_class_declaration.parent = p_type_declaration_ref;
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_declaration.production_kind.g_type_declaration_1, p_type_declaration_ref);
			return p_type_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// type-declaration: struct-declaration

		//

		public type_declaration type_declaration_2 (struct_declaration p_struct_declaration)
		{
			type_declaration p_type_declaration_ref = new type_declaration(p_struct_declaration);
			p_struct_declaration.parent = p_type_declaration_ref;
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_declaration.production_kind.g_type_declaration_2, p_type_declaration_ref);
			return p_type_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// type-declaration: interface-declaration

		//

		public type_declaration type_declaration_3 (interface_declaration p_interface_declaration)
		{
			type_declaration p_type_declaration_ref = new type_declaration(p_interface_declaration);
			p_interface_declaration.parent = p_type_declaration_ref;
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_declaration.production_kind.g_type_declaration_3, p_type_declaration_ref);
			return p_type_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// type-declaration: enum-declaration

		//

		public type_declaration type_declaration_4 (enum_declaration p_enum_declaration)
		{
			type_declaration p_type_declaration_ref = new type_declaration(p_enum_declaration);
			p_enum_declaration.parent = p_type_declaration_ref;
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_declaration.production_kind.g_type_declaration_4, p_type_declaration_ref);
			return p_type_declaration_ref;
		}

		//
		// create syntax tree node associated with production
		// type-declaration: delegate-declaration

		//

		public type_declaration type_declaration_5 (delegate_declaration p_delegate_declaration)
		{
			type_declaration p_type_declaration_ref = new type_declaration(p_delegate_declaration);
			p_delegate_declaration.parent = p_type_declaration_ref;
			Raise_type_declaration_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_declaration.production_kind.g_type_declaration_5, p_type_declaration_ref);
			return p_type_declaration_ref;
		}
		#endregion
	};
}
