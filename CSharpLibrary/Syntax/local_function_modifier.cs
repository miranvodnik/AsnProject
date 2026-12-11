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
	// class associated with syntax rule local-function-modifier
	//

	[DataContract]
	public class	local_function_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule local-function-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule local-function-modifier
		{
			g_local_function_modifier_1 = 1,	// async

			g_local_function_modifier_2 = 2,	// unsafe

		};
		#endregion
		#region production markers associated with the syntax rule local-function-modifier

		// markers associated with production: local-function-modifier -> async

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: local-function-modifier -> unsafe

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule local-function-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule local-function-modifier

		//
		// Constructor associated with the following production(s)
		// local-function-modifier -> async

		// local-function-modifier -> unsafe

		//

		public local_function_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._local_function_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_local_function_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_async = p_token;
				break;
			case production_kind.g_local_function_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_unsafe = p_token;
				break;
			default:
				{
					string[] args = new string[] { "local_function_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public local_function_modifier () { }

		// Copy constructor

		public local_function_modifier (local_function_modifier p_local_function_modifier) : base (p_local_function_modifier.id, p_local_function_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_local_function_modifier.appInfo;
			switch ((production_kind) p_local_function_modifier.kind)
			{
				case production_kind.g_local_function_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_async = (p_local_function_modifier.m_async != null) ? new SyntaxTreeToken (p_local_function_modifier.m_async) : null) != null) m_async.parent = this;
					break;
				case production_kind.g_local_function_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe = (p_local_function_modifier.m_unsafe != null) ? new SyntaxTreeToken (p_local_function_modifier.m_unsafe) : null) != null) m_unsafe.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "local_function_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new local_function_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_async?.Dispose ();
			m_unsafe?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule local-function-modifier

		// Content changing function(s) associated with production(s) of syntax rule local-function-modifier

		//
		// Content changing function associated with following production(s)
		// local-function-modifier -> async

		// local-function-modifier -> unsafe

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_local_function_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_async = p_token;
				break;
			case production_kind.g_local_function_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_unsafe = p_token;
				break;
			default:
				{
					string[] args = new string[] { "local_function_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule local-function-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_async != null) && m_async.checkInclusion (element) ||
				(m_unsafe != null) && m_unsafe.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule local-function-modifier

		//
		// emit production tree node associated with any production of syntax rule local-function-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_local_function_modifier_1:
					// emit syntax tree node associated with production
					// local-function-modifier: async

					s += m_async.Emit (depth - 1);
				break;
				case production_kind.g_local_function_modifier_2:
					// emit syntax tree node associated with production
					// local-function-modifier: unsafe

					s += m_unsafe.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule local-function-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "local_function_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_local_function_modifier_1:
					// emit syntax tree node associated with production
					// local-function-modifier: async

					s += "async";
				break;
				case production_kind.g_local_function_modifier_2:
					// emit syntax tree node associated with production
					// local-function-modifier: unsafe

					s += "unsafe";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule local-function-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			local_function_modifier.production_kind kind = (local_function_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case local_function_modifier.production_kind.g_local_function_modifier_1:
					// traverse syntax tree node associated with production
					// local-function-modifier: async

						m_async.Visit (visitor, appData);
				break;
				case local_function_modifier.production_kind.g_local_function_modifier_2:
					// traverse syntax tree node associated with production
					// local-function-modifier: unsafe

						m_unsafe.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_async?.reparent (this);
			m_unsafe?.reparent (this);
		}

		//
		// initialize object associated with syntax rule local-function-modifier
		//

		public void _init ()
		{
			m_async = null;
			m_unsafe = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule local-function-modifier

		// counter of all nodes associated with syntax rule local-function-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule local-function-modifier
		[DataMember (Name = "m_async")] public SyntaxTreeToken m_async { get; private set; }
		[DataMember (Name = "m_unsafe")] public SyntaxTreeToken m_unsafe { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule local-function-modifier

		// delegate function (callback) prototype associated with syntax rule local-function-modifier
		public delegate bool local_function_modifier_Callback (SyntaxTreeCallbackReason reason, local_function_modifier.production_kind kind, local_function_modifier p_local_function_modifier);

		// event associated with syntax rule local-function-modifier
		public event local_function_modifier_Callback local_function_modifier_Event;

		// event trigger associated with syntax rule local-function-modifier
		public bool Raise_local_function_modifier_Event (SyntaxTreeCallbackReason reason, local_function_modifier.production_kind kind, local_function_modifier p_local_function_modifier)
		{
			bool? status = local_function_modifier_Event?.Invoke (reason, kind, p_local_function_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule local-function-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifier
		//

		public void Traverse (local_function_modifier p_local_function_modifier)
		{
			if (p_local_function_modifier.isLocked())
				return;
			p_local_function_modifier.dolock();
			local_function_modifier.production_kind kind = (local_function_modifier.production_kind) p_local_function_modifier.kind;
			p_local_function_modifier.turn_reset ();
			if (Raise_local_function_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_local_function_modifier))
			switch (kind)
			{
				case local_function_modifier.production_kind.g_local_function_modifier_1:
					// traverse syntax tree node associated with production
					// local-function-modifier: async

				break;
				case local_function_modifier.production_kind.g_local_function_modifier_2:
					// traverse syntax tree node associated with production
					// local-function-modifier: unsafe

				break;
			}
			Raise_local_function_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_local_function_modifier);
			p_local_function_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule local-function-modifier
		//

		public void TraverseCommon (local_function_modifier p_local_function_modifier)
		{
			local_function_modifier.production_kind kind = (local_function_modifier.production_kind) p_local_function_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_local_function_modifier))
			switch (kind)
			{
				case local_function_modifier.production_kind.g_local_function_modifier_1:
					// traverse syntax tree node associated with production
					// local-function-modifier: async

						TraverseCommon (p_local_function_modifier.m_async);
				break;
				case local_function_modifier.production_kind.g_local_function_modifier_2:
					// traverse syntax tree node associated with production
					// local-function-modifier: unsafe

						TraverseCommon (p_local_function_modifier.m_unsafe);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_local_function_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule local-function-modifier

		//
		// create syntax tree node associated with production
		// local-function-modifier: async

		//

		public local_function_modifier local_function_modifier_1 (SyntaxTreeToken p_token)
		{
			local_function_modifier p_local_function_modifier_ref = new local_function_modifier(p_token, 1);
			p_token.parent = p_local_function_modifier_ref;
			Raise_local_function_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_modifier.production_kind.g_local_function_modifier_1, p_local_function_modifier_ref);
			return p_local_function_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// local-function-modifier: unsafe

		//

		public local_function_modifier local_function_modifier_2 (SyntaxTreeToken p_token)
		{
			local_function_modifier p_local_function_modifier_ref = new local_function_modifier(p_token, 2);
			p_token.parent = p_local_function_modifier_ref;
			Raise_local_function_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, local_function_modifier.production_kind.g_local_function_modifier_2, p_local_function_modifier_ref);
			return p_local_function_modifier_ref;
		}
		#endregion
	};
}
