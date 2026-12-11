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
	// class associated with syntax rule this-access
	//

	[DataContract]
	public class	this_access : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule this-access
		public enum production_kind : ushort	// enumerated production(s) of syntax rule this-access
		{
			g_this_access_1 = 1,	// this

		};
		#endregion
		#region production markers associated with the syntax rule this-access

		// markers associated with production: this-access -> this

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule this-access

		// Constructor declaration(s) associated with production(s) of syntax rule this-access

		//
		// Constructor associated with the following production(s)
		// this-access -> this

		//

		public this_access (SyntaxTreeToken p_token) : base ((uint) ProductionID._this_access_ID, (uint) production_kind.g_this_access_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_this = p_token;
		}

		public this_access () { }

		// Copy constructor

		public this_access (this_access p_this_access) : base (p_this_access.id, p_this_access.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_this_access.appInfo;
			switch ((production_kind) p_this_access.kind)
			{
				case production_kind.g_this_access_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_this = (p_this_access.m_this != null) ? new SyntaxTreeToken (p_this_access.m_this) : null) != null) m_this.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "this_access" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new this_access (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_this?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule this-access

		// Content changing function(s) associated with production(s) of syntax rule this-access

		//
		// Content changing function associated with following production(s)
		// this-access -> this

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_this_access_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_this = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule this-access
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule this-access

		//
		// emit production tree node associated with any production of syntax rule this-access
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_this_access_1:
					// emit syntax tree node associated with production
					// this-access: this

					s += m_this.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule this-access
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "this_access (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_this_access_1:
					// emit syntax tree node associated with production
					// this-access: this

					s += "this";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule this-access

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule this-access with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			this_access.production_kind kind = (this_access.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case this_access.production_kind.g_this_access_1:
					// traverse syntax tree node associated with production
					// this-access: this

						m_this.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_this?.reparent (this);
		}

		//
		// initialize object associated with syntax rule this-access
		//

		public void _init ()
		{
			m_this = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule this-access

		// counter of all nodes associated with syntax rule this-access
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule this-access
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule this-access

		// delegate function (callback) prototype associated with syntax rule this-access
		public delegate bool this_access_Callback (SyntaxTreeCallbackReason reason, this_access.production_kind kind, this_access p_this_access);

		// event associated with syntax rule this-access
		public event this_access_Callback this_access_Event;

		// event trigger associated with syntax rule this-access
		public bool Raise_this_access_Event (SyntaxTreeCallbackReason reason, this_access.production_kind kind, this_access p_this_access)
		{
			bool? status = this_access_Event?.Invoke (reason, kind, p_this_access);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule this-access
		//
		// traverse syntax tree node associated with any production of syntax rule this-access
		//

		public void Traverse (this_access p_this_access)
		{
			if (p_this_access.isLocked())
				return;
			p_this_access.dolock();
			this_access.production_kind kind = (this_access.production_kind) p_this_access.kind;
			p_this_access.turn_reset ();
			if (Raise_this_access_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_this_access))
			switch (kind)
			{
				case this_access.production_kind.g_this_access_1:
					// traverse syntax tree node associated with production
					// this-access: this

				break;
			}
			Raise_this_access_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_this_access);
			p_this_access.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule this-access
		//

		public void TraverseCommon (this_access p_this_access)
		{
			this_access.production_kind kind = (this_access.production_kind) p_this_access.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_this_access))
			switch (kind)
			{
				case this_access.production_kind.g_this_access_1:
					// traverse syntax tree node associated with production
					// this-access: this

						TraverseCommon (p_this_access.m_this);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_this_access);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule this-access

		//
		// create syntax tree node associated with production
		// this-access: this

		//

		public this_access this_access_1 (SyntaxTreeToken p_token)
		{
			this_access p_this_access_ref = new this_access(p_token);
			p_token.parent = p_this_access_ref;
			Raise_this_access_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, this_access.production_kind.g_this_access_1, p_this_access_ref);
			return p_this_access_ref;
		}
		#endregion
	};
}
