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
	// class associated with syntax rule attribute-section
	//

	[DataContract]
	public class	attribute_section : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-section
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-section
		{
			g_attribute_section_1 = 1,	// '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

		};
		#endregion
		#region production markers associated with the syntax rule attribute-section

		// markers associated with production: attribute-section -> '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

		public enum production_marker_1 : ushort
		{
			m_attribute_target_specifier_optional,
			m_attribute_list,
			m_coma_sign_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-section

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-section

		//
		// Constructor associated with the following production(s)
		// attribute-section -> '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

		//

		public attribute_section (SyntaxTreeToken p_token, attribute_target_specifier_optional p_attribute_target_specifier_optional, attribute_list p_attribute_list, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._attribute_section_ID, (uint) production_kind.g_attribute_section_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_lab = p_token;
			children[1] = m_attribute_target_specifier_optional = p_attribute_target_specifier_optional;
			children[2] = m_attribute_list = p_attribute_list;
			children[3] = m_coma_sign_optional = p_coma_sign_optional;
			children[4] = m_rab = p_token_1;
		}

		public attribute_section () { }

		// Copy constructor

		public attribute_section (attribute_section p_attribute_section) : base (p_attribute_section.id, p_attribute_section.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_section.appInfo;
			switch ((production_kind) p_attribute_section.kind)
			{
				case production_kind.g_attribute_section_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_lab = (p_attribute_section.m_lab != null) ? new SyntaxTreeToken (p_attribute_section.m_lab) : null) != null) m_lab.parent = this;
					if ((children [1] = m_attribute_target_specifier_optional = (p_attribute_section.m_attribute_target_specifier_optional != null) ? new attribute_target_specifier_optional (p_attribute_section.m_attribute_target_specifier_optional) : null) != null) m_attribute_target_specifier_optional.parent = this;
					if ((children [2] = m_attribute_list = (p_attribute_section.m_attribute_list != null) ? new attribute_list (p_attribute_section.m_attribute_list) : null) != null) m_attribute_list.parent = this;
					if ((children [3] = m_coma_sign_optional = (p_attribute_section.m_coma_sign_optional != null) ? new coma_sign_optional (p_attribute_section.m_coma_sign_optional) : null) != null) m_coma_sign_optional.parent = this;
					if ((children [4] = m_rab = (p_attribute_section.m_rab != null) ? new SyntaxTreeToken (p_attribute_section.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_section" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_section (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lab?.Dispose ();
			m_attribute_target_specifier_optional?.Dispose ();
			m_attribute_list?.Dispose ();
			m_coma_sign_optional?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-section

		// Content changing function(s) associated with production(s) of syntax rule attribute-section

		//
		// Content changing function associated with following production(s)
		// attribute-section -> '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

		//

		public void change(SyntaxTreeToken p_token, attribute_target_specifier_optional p_attribute_target_specifier_optional, attribute_list p_attribute_list, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_section_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_lab = p_token;
			children [1] = m_attribute_target_specifier_optional = p_attribute_target_specifier_optional;
			children [2] = m_attribute_list = p_attribute_list;
			children [3] = m_coma_sign_optional = p_coma_sign_optional;
			children [4] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-section
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_attribute_target_specifier_optional != null) && m_attribute_target_specifier_optional.checkInclusion (element) ||
				(m_attribute_list != null) && m_attribute_list.checkInclusion (element) ||
				(m_coma_sign_optional != null) && m_coma_sign_optional.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-section

		//
		// emit production tree node associated with any production of syntax rule attribute-section
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_section_1:
					// emit syntax tree node associated with production
					// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_attribute_target_specifier_optional.Emit (depth - 1);
					s += " ";
					s += m_attribute_list.Emit (depth - 1);
					s += " ";
					s += m_coma_sign_optional.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-section
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_section (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_section_1:
					// emit syntax tree node associated with production
					// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

					s += "lab";
					s += ' ';
					s += m_attribute_target_specifier_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_attribute_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_coma_sign_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-section

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-section with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_section.production_kind kind = (attribute_section.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_section.production_kind.g_attribute_section_1:
					// traverse syntax tree node associated with production
					// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

						m_lab.Visit (visitor, appData);
						m_attribute_target_specifier_optional.Visit (visitor, appData);
						m_attribute_list.Visit (visitor, appData);
						m_coma_sign_optional.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lab?.reparent (this);
			m_attribute_target_specifier_optional?.reparent (this);
			m_attribute_list?.reparent (this);
			m_coma_sign_optional?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-section
		//

		public void _init ()
		{
			m_lab = null;
			m_attribute_target_specifier_optional = null;
			m_attribute_list = null;
			m_coma_sign_optional = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-section

		// counter of all nodes associated with syntax rule attribute-section
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-section
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_attribute_target_specifier_optional")] public attribute_target_specifier_optional m_attribute_target_specifier_optional { get; private set; }
		[DataMember (Name = "m_attribute_list")] public attribute_list m_attribute_list { get; private set; }
		[DataMember (Name = "m_coma_sign_optional")] public coma_sign_optional m_coma_sign_optional { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-section

		// delegate function (callback) prototype associated with syntax rule attribute-section
		public delegate bool attribute_section_Callback (SyntaxTreeCallbackReason reason, attribute_section.production_kind kind, attribute_section p_attribute_section);

		// event associated with syntax rule attribute-section
		public event attribute_section_Callback attribute_section_Event;

		// event trigger associated with syntax rule attribute-section
		public bool Raise_attribute_section_Event (SyntaxTreeCallbackReason reason, attribute_section.production_kind kind, attribute_section p_attribute_section)
		{
			bool? status = attribute_section_Event?.Invoke (reason, kind, p_attribute_section);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-section
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-section
		//

		public void Traverse (attribute_section p_attribute_section)
		{
			if (p_attribute_section.isLocked())
				return;
			p_attribute_section.dolock();
			attribute_section.production_kind kind = (attribute_section.production_kind) p_attribute_section.kind;
			p_attribute_section.turn_reset ();
			if (Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_section))
			switch (kind)
			{
				case attribute_section.production_kind.g_attribute_section_1:
					// traverse syntax tree node associated with production
					// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

					if (Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_section))
						Traverse (p_attribute_section.m_attribute_target_specifier_optional);
					p_attribute_section.turn_inc ();
					if (Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_section))
						Traverse (p_attribute_section.m_attribute_list);
					p_attribute_section.turn_inc ();
					if (Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_section))
						Traverse (p_attribute_section.m_coma_sign_optional);
					p_attribute_section.turn_inc ();
					Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_section);
				break;
			}
			Raise_attribute_section_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_section);
			p_attribute_section.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-section
		//

		public void TraverseCommon (attribute_section p_attribute_section)
		{
			attribute_section.production_kind kind = (attribute_section.production_kind) p_attribute_section.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_section))
			switch (kind)
			{
				case attribute_section.production_kind.g_attribute_section_1:
					// traverse syntax tree node associated with production
					// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

						TraverseCommon (p_attribute_section.m_lab);
						TraverseCommon (p_attribute_section.m_attribute_target_specifier_optional);
						TraverseCommon (p_attribute_section.m_attribute_list);
						TraverseCommon (p_attribute_section.m_coma_sign_optional);
						TraverseCommon (p_attribute_section.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_section);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-section

		//
		// create syntax tree node associated with production
		// attribute-section: '[' attribute-target-specifier-optional attribute-list coma-sign-optional ']'

		//

		public attribute_section attribute_section_1 (SyntaxTreeToken p_token, attribute_target_specifier_optional p_attribute_target_specifier_optional, attribute_list p_attribute_list, coma_sign_optional p_coma_sign_optional, SyntaxTreeToken p_token_1)
		{
			attribute_section p_attribute_section_ref = new attribute_section(p_token, p_attribute_target_specifier_optional, p_attribute_list, p_coma_sign_optional, p_token_1);
			p_token.parent = p_attribute_section_ref;
			p_attribute_target_specifier_optional.parent = p_attribute_section_ref;
			p_attribute_list.parent = p_attribute_section_ref;
			p_coma_sign_optional.parent = p_attribute_section_ref;
			p_token_1.parent = p_attribute_section_ref;
			Raise_attribute_section_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_section.production_kind.g_attribute_section_1, p_attribute_section_ref);
			return p_attribute_section_ref;
		}
		#endregion
	};
}
