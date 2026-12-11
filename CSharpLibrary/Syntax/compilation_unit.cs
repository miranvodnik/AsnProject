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
	// class associated with syntax rule compilation-unit
	//

	[DataContract]
	public class	compilation_unit : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule compilation-unit
		public enum production_kind : ushort	// enumerated production(s) of syntax rule compilation-unit
		{
			g_compilation_unit_1 = 1,	// extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

		};
		#endregion
		#region production markers associated with the syntax rule compilation-unit

		// markers associated with production: compilation-unit -> extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

		public enum production_marker_1 : ushort
		{
			m_extern_alias_directives_optional,
			m_global_using_directives_optional,
			m_using_directives_optional,
			m_global_attributes_optional,
			m_namespace_member_declarations_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule compilation-unit

		// Constructor declaration(s) associated with production(s) of syntax rule compilation-unit

		//
		// Constructor associated with the following production(s)
		// compilation-unit -> extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

		//

		public compilation_unit (extern_alias_directives_optional p_extern_alias_directives_optional, global_using_directives_optional p_global_using_directives_optional, using_directives_optional p_using_directives_optional, global_attributes_optional p_global_attributes_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional) : base ((uint) ProductionID._compilation_unit_ID, (uint) production_kind.g_compilation_unit_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_extern_alias_directives_optional = p_extern_alias_directives_optional;
			children[1] = m_global_using_directives_optional = p_global_using_directives_optional;
			children[2] = m_using_directives_optional = p_using_directives_optional;
			children[3] = m_global_attributes_optional = p_global_attributes_optional;
			children[4] = m_namespace_member_declarations_optional = p_namespace_member_declarations_optional;
		}

		public compilation_unit () { }

		// Copy constructor

		public compilation_unit (compilation_unit p_compilation_unit) : base (p_compilation_unit.id, p_compilation_unit.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_compilation_unit.appInfo;
			switch ((production_kind) p_compilation_unit.kind)
			{
				case production_kind.g_compilation_unit_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_extern_alias_directives_optional = (p_compilation_unit.m_extern_alias_directives_optional != null) ? new extern_alias_directives_optional (p_compilation_unit.m_extern_alias_directives_optional) : null) != null) m_extern_alias_directives_optional.parent = this;
					if ((children [1] = m_global_using_directives_optional = (p_compilation_unit.m_global_using_directives_optional != null) ? new global_using_directives_optional (p_compilation_unit.m_global_using_directives_optional) : null) != null) m_global_using_directives_optional.parent = this;
					if ((children [2] = m_using_directives_optional = (p_compilation_unit.m_using_directives_optional != null) ? new using_directives_optional (p_compilation_unit.m_using_directives_optional) : null) != null) m_using_directives_optional.parent = this;
					if ((children [3] = m_global_attributes_optional = (p_compilation_unit.m_global_attributes_optional != null) ? new global_attributes_optional (p_compilation_unit.m_global_attributes_optional) : null) != null) m_global_attributes_optional.parent = this;
					if ((children [4] = m_namespace_member_declarations_optional = (p_compilation_unit.m_namespace_member_declarations_optional != null) ? new namespace_member_declarations_optional (p_compilation_unit.m_namespace_member_declarations_optional) : null) != null) m_namespace_member_declarations_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "compilation_unit" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new compilation_unit (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_extern_alias_directives_optional?.Dispose ();
			m_global_using_directives_optional?.Dispose ();
			m_using_directives_optional?.Dispose ();
			m_global_attributes_optional?.Dispose ();
			m_namespace_member_declarations_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule compilation-unit

		// Content changing function(s) associated with production(s) of syntax rule compilation-unit

		//
		// Content changing function associated with following production(s)
		// compilation-unit -> extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

		//

		public void change(extern_alias_directives_optional p_extern_alias_directives_optional, global_using_directives_optional p_global_using_directives_optional, using_directives_optional p_using_directives_optional, global_attributes_optional p_global_attributes_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_compilation_unit_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_extern_alias_directives_optional = p_extern_alias_directives_optional;
			children [1] = m_global_using_directives_optional = p_global_using_directives_optional;
			children [2] = m_using_directives_optional = p_using_directives_optional;
			children [3] = m_global_attributes_optional = p_global_attributes_optional;
			children [4] = m_namespace_member_declarations_optional = p_namespace_member_declarations_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule compilation-unit
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_extern_alias_directives_optional != null) && m_extern_alias_directives_optional.checkInclusion (element) ||
				(m_global_using_directives_optional != null) && m_global_using_directives_optional.checkInclusion (element) ||
				(m_using_directives_optional != null) && m_using_directives_optional.checkInclusion (element) ||
				(m_global_attributes_optional != null) && m_global_attributes_optional.checkInclusion (element) ||
				(m_namespace_member_declarations_optional != null) && m_namespace_member_declarations_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule compilation-unit

		//
		// emit production tree node associated with any production of syntax rule compilation-unit
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_compilation_unit_1:
					// emit syntax tree node associated with production
					// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

					s += m_extern_alias_directives_optional.Emit (depth - 1);
					s += " ";
					s += m_global_using_directives_optional.Emit (depth - 1);
					s += " ";
					s += m_using_directives_optional.Emit (depth - 1);
					s += " ";
					s += m_global_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_namespace_member_declarations_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule compilation-unit
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "compilation_unit (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_compilation_unit_1:
					// emit syntax tree node associated with production
					// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

					s += m_extern_alias_directives_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_global_using_directives_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_using_directives_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_global_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_namespace_member_declarations_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule compilation-unit

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule compilation-unit with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			compilation_unit.production_kind kind = (compilation_unit.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case compilation_unit.production_kind.g_compilation_unit_1:
					// traverse syntax tree node associated with production
					// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

						m_extern_alias_directives_optional.Visit (visitor, appData);
						m_global_using_directives_optional.Visit (visitor, appData);
						m_using_directives_optional.Visit (visitor, appData);
						m_global_attributes_optional.Visit (visitor, appData);
						m_namespace_member_declarations_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_extern_alias_directives_optional?.reparent (this);
			m_global_using_directives_optional?.reparent (this);
			m_using_directives_optional?.reparent (this);
			m_global_attributes_optional?.reparent (this);
			m_namespace_member_declarations_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule compilation-unit
		//

		public void _init ()
		{
			m_extern_alias_directives_optional = null;
			m_global_using_directives_optional = null;
			m_using_directives_optional = null;
			m_global_attributes_optional = null;
			m_namespace_member_declarations_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule compilation-unit

		// counter of all nodes associated with syntax rule compilation-unit
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule compilation-unit
		[DataMember (Name = "m_extern_alias_directives_optional")] public extern_alias_directives_optional m_extern_alias_directives_optional { get; private set; }
		[DataMember (Name = "m_global_using_directives_optional")] public global_using_directives_optional m_global_using_directives_optional { get; private set; }
		[DataMember (Name = "m_using_directives_optional")] public using_directives_optional m_using_directives_optional { get; private set; }
		[DataMember (Name = "m_global_attributes_optional")] public global_attributes_optional m_global_attributes_optional { get; private set; }
		[DataMember (Name = "m_namespace_member_declarations_optional")] public namespace_member_declarations_optional m_namespace_member_declarations_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule compilation-unit

		// delegate function (callback) prototype associated with syntax rule compilation-unit
		public delegate bool compilation_unit_Callback (SyntaxTreeCallbackReason reason, compilation_unit.production_kind kind, compilation_unit p_compilation_unit);

		// event associated with syntax rule compilation-unit
		public event compilation_unit_Callback compilation_unit_Event;

		// event trigger associated with syntax rule compilation-unit
		public bool Raise_compilation_unit_Event (SyntaxTreeCallbackReason reason, compilation_unit.production_kind kind, compilation_unit p_compilation_unit)
		{
			bool? status = compilation_unit_Event?.Invoke (reason, kind, p_compilation_unit);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule compilation-unit
		//
		// traverse syntax tree node associated with any production of syntax rule compilation-unit
		//

		public void Traverse (compilation_unit p_compilation_unit)
		{
			if (p_compilation_unit.isLocked())
				return;
			p_compilation_unit.dolock();
			compilation_unit.production_kind kind = (compilation_unit.production_kind) p_compilation_unit.kind;
			p_compilation_unit.turn_reset ();
			if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_compilation_unit))
			switch (kind)
			{
				case compilation_unit.production_kind.g_compilation_unit_1:
					// traverse syntax tree node associated with production
					// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

					if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit))
						Traverse (p_compilation_unit.m_extern_alias_directives_optional);
					p_compilation_unit.turn_inc ();
					if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit))
						Traverse (p_compilation_unit.m_global_using_directives_optional);
					p_compilation_unit.turn_inc ();
					if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit))
						Traverse (p_compilation_unit.m_using_directives_optional);
					p_compilation_unit.turn_inc ();
					if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit))
						Traverse (p_compilation_unit.m_global_attributes_optional);
					p_compilation_unit.turn_inc ();
					if (Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit))
						Traverse (p_compilation_unit.m_namespace_member_declarations_optional);
					p_compilation_unit.turn_inc ();
					Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_compilation_unit);
				break;
			}
			Raise_compilation_unit_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_compilation_unit);
			p_compilation_unit.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule compilation-unit
		//

		public void TraverseCommon (compilation_unit p_compilation_unit)
		{
			compilation_unit.production_kind kind = (compilation_unit.production_kind) p_compilation_unit.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_compilation_unit))
			switch (kind)
			{
				case compilation_unit.production_kind.g_compilation_unit_1:
					// traverse syntax tree node associated with production
					// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

						TraverseCommon (p_compilation_unit.m_extern_alias_directives_optional);
						TraverseCommon (p_compilation_unit.m_global_using_directives_optional);
						TraverseCommon (p_compilation_unit.m_using_directives_optional);
						TraverseCommon (p_compilation_unit.m_global_attributes_optional);
						TraverseCommon (p_compilation_unit.m_namespace_member_declarations_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_compilation_unit);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule compilation-unit

		//
		// create syntax tree node associated with production
		// compilation-unit: extern-alias-directives-optional global-using-directives-optional using-directives-optional global-attributes-optional namespace-member-declarations-optional

		//

		public compilation_unit compilation_unit_1 (extern_alias_directives_optional p_extern_alias_directives_optional, global_using_directives_optional p_global_using_directives_optional, using_directives_optional p_using_directives_optional, global_attributes_optional p_global_attributes_optional, namespace_member_declarations_optional p_namespace_member_declarations_optional)
		{
			compilation_unit p_compilation_unit_ref = new compilation_unit(p_extern_alias_directives_optional, p_global_using_directives_optional, p_using_directives_optional, p_global_attributes_optional, p_namespace_member_declarations_optional);
			p_extern_alias_directives_optional.parent = p_compilation_unit_ref;
			p_global_using_directives_optional.parent = p_compilation_unit_ref;
			p_using_directives_optional.parent = p_compilation_unit_ref;
			p_global_attributes_optional.parent = p_compilation_unit_ref;
			p_namespace_member_declarations_optional.parent = p_compilation_unit_ref;
			Raise_compilation_unit_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, compilation_unit.production_kind.g_compilation_unit_1, p_compilation_unit_ref);
			return p_compilation_unit_ref;
		}
		#endregion
	};
}
