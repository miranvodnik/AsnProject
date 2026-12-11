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
	// class associated with syntax rule attribute-arguments
	//

	[DataContract]
	public class	attribute_arguments : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-arguments
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-arguments
		{
			g_attribute_arguments_1 = 1,	// '(' positional-argument-list-optional ')'

			g_attribute_arguments_2 = 2,	// '(' positional-argument-list ',' named-argument-list ')'

			g_attribute_arguments_3 = 3,	// '(' named-argument-list ')'

		};
		#endregion
		#region production markers associated with the syntax rule attribute-arguments

		// markers associated with production: attribute-arguments -> '(' positional-argument-list-optional ')'

		public enum production_marker_1 : ushort
		{
			m_positional_argument_list_optional,
			final
		};

		// markers associated with production: attribute-arguments -> '(' positional-argument-list ',' named-argument-list ')'

		public enum production_marker_2 : ushort
		{
			m_positional_argument_list,
			m_named_argument_list,
			final
		};

		// markers associated with production: attribute-arguments -> '(' named-argument-list ')'

		public enum production_marker_3 : ushort
		{
			m_named_argument_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-arguments

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-arguments

		//
		// Constructor associated with the following production(s)
		// attribute-arguments -> '(' positional-argument-list-optional ')'

		//

		public attribute_arguments (SyntaxTreeToken p_token, positional_argument_list_optional p_positional_argument_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._attribute_arguments_ID, (uint) production_kind.g_attribute_arguments_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_positional_argument_list_optional = p_positional_argument_list_optional;
			children[2] = m_rrb = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// attribute-arguments -> '(' positional-argument-list ',' named-argument-list ')'

		//

		public attribute_arguments (SyntaxTreeToken p_token, positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token_1, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._attribute_arguments_ID, (uint) production_kind.g_attribute_arguments_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_lrb = p_token;
			children[1] = m_positional_argument_list = p_positional_argument_list;
			children[2] = m_comma = p_token_1;
			children[3] = m_named_argument_list = p_named_argument_list;
			children[4] = m_rrb = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// attribute-arguments -> '(' named-argument-list ')'

		//

		public attribute_arguments (SyntaxTreeToken p_token, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._attribute_arguments_ID, (uint) production_kind.g_attribute_arguments_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_named_argument_list = p_named_argument_list;
			children[2] = m_rrb = p_token_1;
		}

		public attribute_arguments () { }

		// Copy constructor

		public attribute_arguments (attribute_arguments p_attribute_arguments) : base (p_attribute_arguments.id, p_attribute_arguments.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_arguments.appInfo;
			switch ((production_kind) p_attribute_arguments.kind)
			{
				case production_kind.g_attribute_arguments_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_attribute_arguments.m_lrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_positional_argument_list_optional = (p_attribute_arguments.m_positional_argument_list_optional != null) ? new positional_argument_list_optional (p_attribute_arguments.m_positional_argument_list_optional) : null) != null) m_positional_argument_list_optional.parent = this;
					if ((children [2] = m_rrb = (p_attribute_arguments.m_rrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_attribute_arguments_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_lrb = (p_attribute_arguments.m_lrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_positional_argument_list = (p_attribute_arguments.m_positional_argument_list != null) ? new positional_argument_list (p_attribute_arguments.m_positional_argument_list) : null) != null) m_positional_argument_list.parent = this;
					if ((children [2] = m_comma = (p_attribute_arguments.m_comma != null) ? new SyntaxTreeToken (p_attribute_arguments.m_comma) : null) != null) m_comma.parent = this;
					if ((children [3] = m_named_argument_list = (p_attribute_arguments.m_named_argument_list != null) ? new named_argument_list (p_attribute_arguments.m_named_argument_list) : null) != null) m_named_argument_list.parent = this;
					if ((children [4] = m_rrb = (p_attribute_arguments.m_rrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_attribute_arguments_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_attribute_arguments.m_lrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_named_argument_list = (p_attribute_arguments.m_named_argument_list != null) ? new named_argument_list (p_attribute_arguments.m_named_argument_list) : null) != null) m_named_argument_list.parent = this;
					if ((children [2] = m_rrb = (p_attribute_arguments.m_rrb != null) ? new SyntaxTreeToken (p_attribute_arguments.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_arguments" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_arguments (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_positional_argument_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_positional_argument_list?.Dispose ();
			m_comma?.Dispose ();
			m_named_argument_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-arguments

		// Content changing function(s) associated with production(s) of syntax rule attribute-arguments

		//
		// Content changing function associated with following production(s)
		// attribute-arguments -> '(' positional-argument-list-optional ')'

		//

		public void change(SyntaxTreeToken p_token, positional_argument_list_optional p_positional_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_arguments_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_positional_argument_list_optional = p_positional_argument_list_optional;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-arguments -> '(' positional-argument-list ',' named-argument-list ')'

		//

		public void change(SyntaxTreeToken p_token, positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token_1, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_arguments_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_lrb = p_token;
			children [1] = m_positional_argument_list = p_positional_argument_list;
			children [2] = m_comma = p_token_1;
			children [3] = m_named_argument_list = p_named_argument_list;
			children [4] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-arguments -> '(' named-argument-list ')'

		//

		public void change(SyntaxTreeToken p_token, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_arguments_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_named_argument_list = p_named_argument_list;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-arguments
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_positional_argument_list_optional != null) && m_positional_argument_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_positional_argument_list != null) && m_positional_argument_list.checkInclusion (element) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				(m_named_argument_list != null) && m_named_argument_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-arguments

		//
		// emit production tree node associated with any production of syntax rule attribute-arguments
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_arguments_1:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list-optional ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_positional_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_attribute_arguments_2:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_positional_argument_list.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_named_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_attribute_arguments_3:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' named-argument-list ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_named_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-arguments
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_arguments (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_arguments_1:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list-optional ')'

					s += "lrb";
					s += ' ';
					s += m_positional_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_attribute_arguments_2:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

					s += "lrb";
					s += ' ';
					s += m_positional_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_named_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_attribute_arguments_3:
					// emit syntax tree node associated with production
					// attribute-arguments: '(' named-argument-list ')'

					s += "lrb";
					s += ' ';
					s += m_named_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-arguments

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_arguments.production_kind kind = (attribute_arguments.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_arguments.production_kind.g_attribute_arguments_1:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list-optional ')'

						m_lrb.Visit (visitor, appData);
						m_positional_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_2:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

						m_lrb.Visit (visitor, appData);
						m_positional_argument_list.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_named_argument_list.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_3:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' named-argument-list ')'

						m_lrb.Visit (visitor, appData);
						m_named_argument_list.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_positional_argument_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_positional_argument_list?.reparent (this);
			m_comma?.reparent (this);
			m_named_argument_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-arguments
		//

		public void _init ()
		{
			m_lrb = null;
			m_positional_argument_list_optional = null;
			m_rrb = null;
			m_positional_argument_list = null;
			m_comma = null;
			m_named_argument_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-arguments

		// counter of all nodes associated with syntax rule attribute-arguments
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-arguments
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_positional_argument_list_optional")] public positional_argument_list_optional m_positional_argument_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_positional_argument_list")] public positional_argument_list m_positional_argument_list { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_named_argument_list")] public named_argument_list m_named_argument_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-arguments

		// delegate function (callback) prototype associated with syntax rule attribute-arguments
		public delegate bool attribute_arguments_Callback (SyntaxTreeCallbackReason reason, attribute_arguments.production_kind kind, attribute_arguments p_attribute_arguments);

		// event associated with syntax rule attribute-arguments
		public event attribute_arguments_Callback attribute_arguments_Event;

		// event trigger associated with syntax rule attribute-arguments
		public bool Raise_attribute_arguments_Event (SyntaxTreeCallbackReason reason, attribute_arguments.production_kind kind, attribute_arguments p_attribute_arguments)
		{
			bool? status = attribute_arguments_Event?.Invoke (reason, kind, p_attribute_arguments);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-arguments
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments
		//

		public void Traverse (attribute_arguments p_attribute_arguments)
		{
			if (p_attribute_arguments.isLocked())
				return;
			p_attribute_arguments.dolock();
			attribute_arguments.production_kind kind = (attribute_arguments.production_kind) p_attribute_arguments.kind;
			p_attribute_arguments.turn_reset ();
			if (Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_arguments))
			switch (kind)
			{
				case attribute_arguments.production_kind.g_attribute_arguments_1:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list-optional ')'

					if (Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments))
						Traverse (p_attribute_arguments.m_positional_argument_list_optional);
					p_attribute_arguments.turn_inc ();
					Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_2:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

					if (Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments))
						Traverse (p_attribute_arguments.m_positional_argument_list);
					p_attribute_arguments.turn_inc ();
					if (Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments))
						Traverse (p_attribute_arguments.m_named_argument_list);
					p_attribute_arguments.turn_inc ();
					Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_3:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' named-argument-list ')'

					if (Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments))
						Traverse (p_attribute_arguments.m_named_argument_list);
					p_attribute_arguments.turn_inc ();
					Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments);
				break;
			}
			Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_arguments);
			p_attribute_arguments.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments
		//

		public void TraverseCommon (attribute_arguments p_attribute_arguments)
		{
			attribute_arguments.production_kind kind = (attribute_arguments.production_kind) p_attribute_arguments.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_arguments))
			switch (kind)
			{
				case attribute_arguments.production_kind.g_attribute_arguments_1:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list-optional ')'

						TraverseCommon (p_attribute_arguments.m_lrb);
						TraverseCommon (p_attribute_arguments.m_positional_argument_list_optional);
						TraverseCommon (p_attribute_arguments.m_rrb);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_2:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

						TraverseCommon (p_attribute_arguments.m_lrb);
						TraverseCommon (p_attribute_arguments.m_positional_argument_list);
						TraverseCommon (p_attribute_arguments.m_comma);
						TraverseCommon (p_attribute_arguments.m_named_argument_list);
						TraverseCommon (p_attribute_arguments.m_rrb);
				break;
				case attribute_arguments.production_kind.g_attribute_arguments_3:
					// traverse syntax tree node associated with production
					// attribute-arguments: '(' named-argument-list ')'

						TraverseCommon (p_attribute_arguments.m_lrb);
						TraverseCommon (p_attribute_arguments.m_named_argument_list);
						TraverseCommon (p_attribute_arguments.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_arguments);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-arguments

		//
		// create syntax tree node associated with production
		// attribute-arguments: '(' positional-argument-list-optional ')'

		//

		public attribute_arguments attribute_arguments_1 (SyntaxTreeToken p_token, positional_argument_list_optional p_positional_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			attribute_arguments p_attribute_arguments_ref = new attribute_arguments(p_token, p_positional_argument_list_optional, p_token_1);
			p_token.parent = p_attribute_arguments_ref;
			p_positional_argument_list_optional.parent = p_attribute_arguments_ref;
			p_token_1.parent = p_attribute_arguments_ref;
			Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_arguments.production_kind.g_attribute_arguments_1, p_attribute_arguments_ref);
			return p_attribute_arguments_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-arguments: '(' positional-argument-list ',' named-argument-list ')'

		//

		public attribute_arguments attribute_arguments_2 (SyntaxTreeToken p_token, positional_argument_list p_positional_argument_list, SyntaxTreeToken p_token_1, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_2)
		{
			attribute_arguments p_attribute_arguments_ref = new attribute_arguments(p_token, p_positional_argument_list, p_token_1, p_named_argument_list, p_token_2);
			p_token.parent = p_attribute_arguments_ref;
			p_positional_argument_list.parent = p_attribute_arguments_ref;
			p_token_1.parent = p_attribute_arguments_ref;
			p_named_argument_list.parent = p_attribute_arguments_ref;
			p_token_2.parent = p_attribute_arguments_ref;
			Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_arguments.production_kind.g_attribute_arguments_2, p_attribute_arguments_ref);
			return p_attribute_arguments_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-arguments: '(' named-argument-list ')'

		//

		public attribute_arguments attribute_arguments_3 (SyntaxTreeToken p_token, named_argument_list p_named_argument_list, SyntaxTreeToken p_token_1)
		{
			attribute_arguments p_attribute_arguments_ref = new attribute_arguments(p_token, p_named_argument_list, p_token_1);
			p_token.parent = p_attribute_arguments_ref;
			p_named_argument_list.parent = p_attribute_arguments_ref;
			p_token_1.parent = p_attribute_arguments_ref;
			Raise_attribute_arguments_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_arguments.production_kind.g_attribute_arguments_3, p_attribute_arguments_ref);
			return p_attribute_arguments_ref;
		}
		#endregion
	};
}
