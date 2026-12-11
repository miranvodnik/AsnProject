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
	// class associated with syntax rule dependent-access
	//

	[DataContract]
	public class	dependent_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule dependent-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule dependent-access
		{
			g_dependent_access_1 = 1,	// '.' simple-name

			g_dependent_access_2 = 2,	// '[' argument-list ']'

			g_dependent_access_3 = 3,	// '(' argument-list-optional ')'

		};
		#endregion
		#region production markers associated with the syntax rule dependent-access

		// markers associated with production: dependent-access -> '.' simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: dependent-access -> '[' argument-list ']'

		public enum production_marker_2 : ushort
		{
			m_argument_list,
			final
		};

		// markers associated with production: dependent-access -> '(' argument-list-optional ')'

		public enum production_marker_3 : ushort
		{
			m_argument_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule dependent-access

		// Constructor declaration(s) associated with production(s) of syntax rule dependent-access

		//
		// Constructor associated with the following production(s)
		// dependent-access -> '.' simple-name

		//

		public dependent_access (SyntaxTreeToken p_token, simple_name p_simple_name) : base ((uint) ProductionID._dependent_access_ID, (uint) production_kind.g_dependent_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_dot = p_token;
			children[1] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// dependent-access -> '[' argument-list ']'

		//

		public dependent_access (SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._dependent_access_ID, (uint) production_kind.g_dependent_access_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lab = p_token;
			children[1] = m_argument_list = p_argument_list;
			children[2] = m_rab = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// dependent-access -> '(' argument-list-optional ')'

		//

		public dependent_access (SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._dependent_access_ID, (uint) production_kind.g_dependent_access_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_argument_list_optional = p_argument_list_optional;
			children[2] = m_rrb = p_token_1;
		}

		public dependent_access () { }

		// Copy constructor

		public dependent_access (dependent_access p_dependent_access) : base (p_dependent_access.id, p_dependent_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_dependent_access.appInfo;
			switch ((production_kind) p_dependent_access.kind)
			{
				case production_kind.g_dependent_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_dot = (p_dependent_access.m_dot != null) ? new SyntaxTreeToken (p_dependent_access.m_dot) : null) != null) m_dot.parent = this;
					if ((children [1] = m_simple_name = (p_dependent_access.m_simple_name != null) ? new simple_name (p_dependent_access.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_dependent_access_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lab = (p_dependent_access.m_lab != null) ? new SyntaxTreeToken (p_dependent_access.m_lab) : null) != null) m_lab.parent = this;
					if ((children [1] = m_argument_list = (p_dependent_access.m_argument_list != null) ? new argument_list (p_dependent_access.m_argument_list) : null) != null) m_argument_list.parent = this;
					if ((children [2] = m_rab = (p_dependent_access.m_rab != null) ? new SyntaxTreeToken (p_dependent_access.m_rab) : null) != null) m_rab.parent = this;
					break;
				case production_kind.g_dependent_access_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_dependent_access.m_lrb != null) ? new SyntaxTreeToken (p_dependent_access.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_argument_list_optional = (p_dependent_access.m_argument_list_optional != null) ? new argument_list_optional (p_dependent_access.m_argument_list_optional) : null) != null) m_argument_list_optional.parent = this;
					if ((children [2] = m_rrb = (p_dependent_access.m_rrb != null) ? new SyntaxTreeToken (p_dependent_access.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "dependent_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new dependent_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_dot?.Dispose ();
			m_simple_name?.Dispose ();
			m_lab?.Dispose ();
			m_argument_list?.Dispose ();
			m_rab?.Dispose ();
			m_lrb?.Dispose ();
			m_argument_list_optional?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule dependent-access

		// Content changing function(s) associated with production(s) of syntax rule dependent-access

		//
		// Content changing function associated with following production(s)
		// dependent-access -> '.' simple-name

		//

		public void change(SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_dependent_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_dot = p_token;
			children [1] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// dependent-access -> '[' argument-list ']'

		//

		public void change(SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_dependent_access_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lab = p_token;
			children [1] = m_argument_list = p_argument_list;
			children [2] = m_rab = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// dependent-access -> '(' argument-list-optional ')'

		//

		public void change(SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_dependent_access_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_argument_list_optional = p_argument_list_optional;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule dependent-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_argument_list != null) && m_argument_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_argument_list_optional != null) && m_argument_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule dependent-access

		//
		// emit production tree node associated with any production of syntax rule dependent-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_dependent_access_1:
					// emit syntax tree node associated with production
					// dependent-access: '.' simple-name

					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
				case production_kind.g_dependent_access_2:
					// emit syntax tree node associated with production
					// dependent-access: '[' argument-list ']'

					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
				case production_kind.g_dependent_access_3:
					// emit syntax tree node associated with production
					// dependent-access: '(' argument-list-optional ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_argument_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule dependent-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "dependent_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_dependent_access_1:
					// emit syntax tree node associated with production
					// dependent-access: '.' simple-name

					s += "dot";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_dependent_access_2:
					// emit syntax tree node associated with production
					// dependent-access: '[' argument-list ']'

					s += "lab";
					s += ' ';
					s += m_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
				case production_kind.g_dependent_access_3:
					// emit syntax tree node associated with production
					// dependent-access: '(' argument-list-optional ')'

					s += "lrb";
					s += ' ';
					s += m_argument_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule dependent-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			dependent_access.production_kind kind = (dependent_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case dependent_access.production_kind.g_dependent_access_1:
					// traverse syntax tree node associated with production
					// dependent-access: '.' simple-name

						m_dot.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
				case dependent_access.production_kind.g_dependent_access_2:
					// traverse syntax tree node associated with production
					// dependent-access: '[' argument-list ']'

						m_lab.Visit (visitor, appData);
						m_argument_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
				case dependent_access.production_kind.g_dependent_access_3:
					// traverse syntax tree node associated with production
					// dependent-access: '(' argument-list-optional ')'

						m_lrb.Visit (visitor, appData);
						m_argument_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_dot?.reparent (this);
			m_simple_name?.reparent (this);
			m_lab?.reparent (this);
			m_argument_list?.reparent (this);
			m_rab?.reparent (this);
			m_lrb?.reparent (this);
			m_argument_list_optional?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule dependent-access
		//

		public void _init ()
		{
			m_dot = null;
			m_simple_name = null;
			m_lab = null;
			m_argument_list = null;
			m_rab = null;
			m_lrb = null;
			m_argument_list_optional = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule dependent-access

		// counter of all nodes associated with syntax rule dependent-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule dependent-access
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_argument_list")] public argument_list m_argument_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_argument_list_optional")] public argument_list_optional m_argument_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule dependent-access

		// delegate function (callback) prototype associated with syntax rule dependent-access
		public delegate bool dependent_access_Callback (SyntaxTreeCallbackReason reason, dependent_access.production_kind kind, dependent_access p_dependent_access);

		// event associated with syntax rule dependent-access
		public event dependent_access_Callback dependent_access_Event;

		// event trigger associated with syntax rule dependent-access
		public bool Raise_dependent_access_Event (SyntaxTreeCallbackReason reason, dependent_access.production_kind kind, dependent_access p_dependent_access)
		{
			bool? status = dependent_access_Event?.Invoke (reason, kind, p_dependent_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule dependent-access
		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access
		//

		public void Traverse (dependent_access p_dependent_access)
		{
			if (p_dependent_access.isLocked())
				return;
			p_dependent_access.dolock();
			dependent_access.production_kind kind = (dependent_access.production_kind) p_dependent_access.kind;
			p_dependent_access.turn_reset ();
			if (Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_dependent_access))
			switch (kind)
			{
				case dependent_access.production_kind.g_dependent_access_1:
					// traverse syntax tree node associated with production
					// dependent-access: '.' simple-name

					if (Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access))
						Traverse (p_dependent_access.m_simple_name);
					p_dependent_access.turn_inc ();
					Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access);
				break;
				case dependent_access.production_kind.g_dependent_access_2:
					// traverse syntax tree node associated with production
					// dependent-access: '[' argument-list ']'

					if (Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access))
						Traverse (p_dependent_access.m_argument_list);
					p_dependent_access.turn_inc ();
					Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access);
				break;
				case dependent_access.production_kind.g_dependent_access_3:
					// traverse syntax tree node associated with production
					// dependent-access: '(' argument-list-optional ')'

					if (Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access))
						Traverse (p_dependent_access.m_argument_list_optional);
					p_dependent_access.turn_inc ();
					Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_dependent_access);
				break;
			}
			Raise_dependent_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_dependent_access);
			p_dependent_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule dependent-access
		//

		public void TraverseCommon (dependent_access p_dependent_access)
		{
			dependent_access.production_kind kind = (dependent_access.production_kind) p_dependent_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_dependent_access))
			switch (kind)
			{
				case dependent_access.production_kind.g_dependent_access_1:
					// traverse syntax tree node associated with production
					// dependent-access: '.' simple-name

						TraverseCommon (p_dependent_access.m_dot);
						TraverseCommon (p_dependent_access.m_simple_name);
				break;
				case dependent_access.production_kind.g_dependent_access_2:
					// traverse syntax tree node associated with production
					// dependent-access: '[' argument-list ']'

						TraverseCommon (p_dependent_access.m_lab);
						TraverseCommon (p_dependent_access.m_argument_list);
						TraverseCommon (p_dependent_access.m_rab);
				break;
				case dependent_access.production_kind.g_dependent_access_3:
					// traverse syntax tree node associated with production
					// dependent-access: '(' argument-list-optional ')'

						TraverseCommon (p_dependent_access.m_lrb);
						TraverseCommon (p_dependent_access.m_argument_list_optional);
						TraverseCommon (p_dependent_access.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_dependent_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule dependent-access

		//
		// create syntax tree node associated with production
		// dependent-access: '.' simple-name

		//

		public dependent_access dependent_access_1 (SyntaxTreeToken p_token, simple_name p_simple_name)
		{
			dependent_access p_dependent_access_ref = new dependent_access(p_token, p_simple_name);
			p_token.parent = p_dependent_access_ref;
			p_simple_name.parent = p_dependent_access_ref;
			Raise_dependent_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dependent_access.production_kind.g_dependent_access_1, p_dependent_access_ref);
			return p_dependent_access_ref;
		}

		//
		// create syntax tree node associated with production
		// dependent-access: '[' argument-list ']'

		//

		public dependent_access dependent_access_2 (SyntaxTreeToken p_token, argument_list p_argument_list, SyntaxTreeToken p_token_1)
		{
			dependent_access p_dependent_access_ref = new dependent_access(p_token, p_argument_list, p_token_1);
			p_token.parent = p_dependent_access_ref;
			p_argument_list.parent = p_dependent_access_ref;
			p_token_1.parent = p_dependent_access_ref;
			Raise_dependent_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dependent_access.production_kind.g_dependent_access_2, p_dependent_access_ref);
			return p_dependent_access_ref;
		}

		//
		// create syntax tree node associated with production
		// dependent-access: '(' argument-list-optional ')'

		//

		public dependent_access dependent_access_3 (SyntaxTreeToken p_token, argument_list_optional p_argument_list_optional, SyntaxTreeToken p_token_1)
		{
			dependent_access p_dependent_access_ref = new dependent_access(p_token, p_argument_list_optional, p_token_1);
			p_token.parent = p_dependent_access_ref;
			p_argument_list_optional.parent = p_dependent_access_ref;
			p_token_1.parent = p_dependent_access_ref;
			Raise_dependent_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, dependent_access.production_kind.g_dependent_access_3, p_dependent_access_ref);
			return p_dependent_access_ref;
		}
		#endregion
	};
}
