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
	// class associated with syntax rule base-access
	//

	[DataContract]
	public class	base_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule base-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule base-access
		{
			g_base_access_1 = 1,	// base '.' simple-name

			g_base_access_2 = 2,	// base '[' argument-list ']'

		};
		#endregion
		#region production markers associated with the syntax rule base-access

		// markers associated with production: base-access -> base '.' simple-name

		public enum production_marker_1 : ushort
		{
			m_simple_name,
			final
		};

		// markers associated with production: base-access -> base '[' argument-list ']'

		public enum production_marker_2 : ushort
		{
			m_argument_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule base-access

		// Constructor declaration(s) associated with production(s) of syntax rule base-access

		//
		// Constructor associated with the following production(s)
		// base-access -> base '.' simple-name

		//

		public base_access (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name) : base ((uint) ProductionID._base_access_ID, (uint) production_kind.g_base_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_base = p_token;
			children[1] = m_dot = p_token_1;
			children[2] = m_simple_name = p_simple_name;
		}

		//
		// Constructor associated with the following production(s)
		// base-access -> base '[' argument-list ']'

		//

		public base_access (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._base_access_ID, (uint) production_kind.g_base_access_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_base = p_token;
			children[1] = m_lab = p_token_1;
			children[2] = m_argument_list = p_argument_list;
			children[3] = m_rab = p_token_2;
		}

		public base_access () { }

		// Copy constructor

		public base_access (base_access p_base_access) : base (p_base_access.id, p_base_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_base_access.appInfo;
			switch ((production_kind) p_base_access.kind)
			{
				case production_kind.g_base_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_base = (p_base_access.m_base != null) ? new SyntaxTreeToken (p_base_access.m_base) : null) != null) m_base.parent = this;
					if ((children [1] = m_dot = (p_base_access.m_dot != null) ? new SyntaxTreeToken (p_base_access.m_dot) : null) != null) m_dot.parent = this;
					if ((children [2] = m_simple_name = (p_base_access.m_simple_name != null) ? new simple_name (p_base_access.m_simple_name) : null) != null) m_simple_name.parent = this;
					break;
				case production_kind.g_base_access_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_base = (p_base_access.m_base != null) ? new SyntaxTreeToken (p_base_access.m_base) : null) != null) m_base.parent = this;
					if ((children [1] = m_lab = (p_base_access.m_lab != null) ? new SyntaxTreeToken (p_base_access.m_lab) : null) != null) m_lab.parent = this;
					if ((children [2] = m_argument_list = (p_base_access.m_argument_list != null) ? new argument_list (p_base_access.m_argument_list) : null) != null) m_argument_list.parent = this;
					if ((children [3] = m_rab = (p_base_access.m_rab != null) ? new SyntaxTreeToken (p_base_access.m_rab) : null) != null) m_rab.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "base_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new base_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_base?.Dispose ();
			m_dot?.Dispose ();
			m_simple_name?.Dispose ();
			m_lab?.Dispose ();
			m_argument_list?.Dispose ();
			m_rab?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule base-access

		// Content changing function(s) associated with production(s) of syntax rule base-access

		//
		// Content changing function associated with following production(s)
		// base-access -> base '.' simple-name

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name)
		{
			_init ();
			this.kind = (uint) production_kind.g_base_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_base = p_token;
			children [1] = m_dot = p_token_1;
			children [2] = m_simple_name = p_simple_name;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// base-access -> base '[' argument-list ']'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_base_access_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_base = p_token;
			children [1] = m_lab = p_token_1;
			children [2] = m_argument_list = p_argument_list;
			children [3] = m_rab = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule base-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_base != null) && m_base.checkInclusion (element) ||
				(m_dot != null) && m_dot.checkInclusion (element) ||
				(m_simple_name != null) && m_simple_name.checkInclusion (element) ||
				(m_lab != null) && m_lab.checkInclusion (element) ||
				(m_argument_list != null) && m_argument_list.checkInclusion (element) ||
				(m_rab != null) && m_rab.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule base-access

		//
		// emit production tree node associated with any production of syntax rule base-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_base_access_1:
					// emit syntax tree node associated with production
					// base-access: base '.' simple-name

					s += m_base.Emit (depth - 1);
					s += " ";
					s += m_dot.Emit (depth - 1);
					s += " ";
					s += m_simple_name.Emit (depth - 1);
				break;
				case production_kind.g_base_access_2:
					// emit syntax tree node associated with production
					// base-access: base '[' argument-list ']'

					s += m_base.Emit (depth - 1);
					s += " ";
					s += m_lab.Emit (depth - 1);
					s += " ";
					s += m_argument_list.Emit (depth - 1);
					s += " ";
					s += m_rab.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule base-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "base_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_base_access_1:
					// emit syntax tree node associated with production
					// base-access: base '.' simple-name

					s += "base";
					s += ' ';
					s += "dot";
					s += ' ';
					s += m_simple_name.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_base_access_2:
					// emit syntax tree node associated with production
					// base-access: base '[' argument-list ']'

					s += "base";
					s += ' ';
					s += "lab";
					s += ' ';
					s += m_argument_list.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rab";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule base-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule base-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			base_access.production_kind kind = (base_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case base_access.production_kind.g_base_access_1:
					// traverse syntax tree node associated with production
					// base-access: base '.' simple-name

						m_base.Visit (visitor, appData);
						m_dot.Visit (visitor, appData);
						m_simple_name.Visit (visitor, appData);
				break;
				case base_access.production_kind.g_base_access_2:
					// traverse syntax tree node associated with production
					// base-access: base '[' argument-list ']'

						m_base.Visit (visitor, appData);
						m_lab.Visit (visitor, appData);
						m_argument_list.Visit (visitor, appData);
						m_rab.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_base?.reparent (this);
			m_dot?.reparent (this);
			m_simple_name?.reparent (this);
			m_lab?.reparent (this);
			m_argument_list?.reparent (this);
			m_rab?.reparent (this);
		}

		//
		// initialize object associated with syntax rule base-access
		//

		public void _init ()
		{
			m_base = null;
			m_dot = null;
			m_simple_name = null;
			m_lab = null;
			m_argument_list = null;
			m_rab = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule base-access

		// counter of all nodes associated with syntax rule base-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule base-access
		[DataMember (Name = "m_base")] public SyntaxTreeToken m_base { get; private set; }
		[DataMember (Name = "m_dot")] public SyntaxTreeToken m_dot { get; private set; }
		[DataMember (Name = "m_simple_name")] public simple_name m_simple_name { get; private set; }
		[DataMember (Name = "m_lab")] public SyntaxTreeToken m_lab { get; private set; }
		[DataMember (Name = "m_argument_list")] public argument_list m_argument_list { get; private set; }
		[DataMember (Name = "m_rab")] public SyntaxTreeToken m_rab { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule base-access

		// delegate function (callback) prototype associated with syntax rule base-access
		public delegate bool base_access_Callback (SyntaxTreeCallbackReason reason, base_access.production_kind kind, base_access p_base_access);

		// event associated with syntax rule base-access
		public event base_access_Callback base_access_Event;

		// event trigger associated with syntax rule base-access
		public bool Raise_base_access_Event (SyntaxTreeCallbackReason reason, base_access.production_kind kind, base_access p_base_access)
		{
			bool? status = base_access_Event?.Invoke (reason, kind, p_base_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule base-access
		//
		// traverse syntax tree node associated with any production of syntax rule base-access
		//

		public void Traverse (base_access p_base_access)
		{
			if (p_base_access.isLocked())
				return;
			p_base_access.dolock();
			base_access.production_kind kind = (base_access.production_kind) p_base_access.kind;
			p_base_access.turn_reset ();
			if (Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_base_access))
			switch (kind)
			{
				case base_access.production_kind.g_base_access_1:
					// traverse syntax tree node associated with production
					// base-access: base '.' simple-name

					if (Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_base_access))
						Traverse (p_base_access.m_simple_name);
					p_base_access.turn_inc ();
					Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_base_access);
				break;
				case base_access.production_kind.g_base_access_2:
					// traverse syntax tree node associated with production
					// base-access: base '[' argument-list ']'

					if (Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_base_access))
						Traverse (p_base_access.m_argument_list);
					p_base_access.turn_inc ();
					Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_base_access);
				break;
			}
			Raise_base_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_base_access);
			p_base_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule base-access
		//

		public void TraverseCommon (base_access p_base_access)
		{
			base_access.production_kind kind = (base_access.production_kind) p_base_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_base_access))
			switch (kind)
			{
				case base_access.production_kind.g_base_access_1:
					// traverse syntax tree node associated with production
					// base-access: base '.' simple-name

						TraverseCommon (p_base_access.m_base);
						TraverseCommon (p_base_access.m_dot);
						TraverseCommon (p_base_access.m_simple_name);
				break;
				case base_access.production_kind.g_base_access_2:
					// traverse syntax tree node associated with production
					// base-access: base '[' argument-list ']'

						TraverseCommon (p_base_access.m_base);
						TraverseCommon (p_base_access.m_lab);
						TraverseCommon (p_base_access.m_argument_list);
						TraverseCommon (p_base_access.m_rab);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_base_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule base-access

		//
		// create syntax tree node associated with production
		// base-access: base '.' simple-name

		//

		public base_access base_access_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, simple_name p_simple_name)
		{
			base_access p_base_access_ref = new base_access(p_token, p_token_1, p_simple_name);
			p_token.parent = p_base_access_ref;
			p_token_1.parent = p_base_access_ref;
			p_simple_name.parent = p_base_access_ref;
			Raise_base_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, base_access.production_kind.g_base_access_1, p_base_access_ref);
			return p_base_access_ref;
		}

		//
		// create syntax tree node associated with production
		// base-access: base '[' argument-list ']'

		//

		public base_access base_access_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, argument_list p_argument_list, SyntaxTreeToken p_token_2)
		{
			base_access p_base_access_ref = new base_access(p_token, p_token_1, p_argument_list, p_token_2);
			p_token.parent = p_base_access_ref;
			p_token_1.parent = p_base_access_ref;
			p_argument_list.parent = p_base_access_ref;
			p_token_2.parent = p_base_access_ref;
			Raise_base_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, base_access.production_kind.g_base_access_2, p_base_access_ref);
			return p_base_access_ref;
		}
		#endregion
	};
}
