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
	// class associated with syntax rule fixed-size-buffer-modifier
	//

	[DataContract]
	public class	fixed_size_buffer_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule fixed-size-buffer-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule fixed-size-buffer-modifier
		{
			g_fixed_size_buffer_modifier_1 = 1,	// new

			g_fixed_size_buffer_modifier_2 = 2,	// public

			g_fixed_size_buffer_modifier_3 = 3,	// protected

			g_fixed_size_buffer_modifier_4 = 4,	// internal

			g_fixed_size_buffer_modifier_5 = 5,	// private

			g_fixed_size_buffer_modifier_6 = 6,	// unsafe

		};
		#endregion
		#region production markers associated with the syntax rule fixed-size-buffer-modifier

		// markers associated with production: fixed-size-buffer-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: fixed-size-buffer-modifier -> unsafe

		public enum production_marker_6 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule fixed-size-buffer-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule fixed-size-buffer-modifier

		//
		// Constructor associated with the following production(s)
		// fixed-size-buffer-modifier -> new

		// fixed-size-buffer-modifier -> public

		// fixed-size-buffer-modifier -> protected

		// fixed-size-buffer-modifier -> internal

		// fixed-size-buffer-modifier -> private

		// fixed-size-buffer-modifier -> unsafe

		//

		public fixed_size_buffer_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._fixed_size_buffer_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_fixed_size_buffer_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_unsafe = p_token;
				break;
			default:
				{
					string[] args = new string[] { "fixed_size_buffer_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public fixed_size_buffer_modifier () { }

		// Copy constructor

		public fixed_size_buffer_modifier (fixed_size_buffer_modifier p_fixed_size_buffer_modifier) : base (p_fixed_size_buffer_modifier.id, p_fixed_size_buffer_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_fixed_size_buffer_modifier.appInfo;
			switch ((production_kind) p_fixed_size_buffer_modifier.kind)
			{
				case production_kind.g_fixed_size_buffer_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_fixed_size_buffer_modifier.m_new != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_fixed_size_buffer_modifier.m_public != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_fixed_size_buffer_modifier.m_protected != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_fixed_size_buffer_modifier.m_internal != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_fixed_size_buffer_modifier.m_private != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_fixed_size_buffer_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe = (p_fixed_size_buffer_modifier.m_unsafe != null) ? new SyntaxTreeToken (p_fixed_size_buffer_modifier.m_unsafe) : null) != null) m_unsafe.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "fixed_size_buffer_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new fixed_size_buffer_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_unsafe?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule fixed-size-buffer-modifier

		// Content changing function(s) associated with production(s) of syntax rule fixed-size-buffer-modifier

		//
		// Content changing function associated with following production(s)
		// fixed-size-buffer-modifier -> new

		// fixed-size-buffer-modifier -> public

		// fixed-size-buffer-modifier -> protected

		// fixed-size-buffer-modifier -> internal

		// fixed-size-buffer-modifier -> private

		// fixed-size-buffer-modifier -> unsafe

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_fixed_size_buffer_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_fixed_size_buffer_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_unsafe = p_token;
				break;
			default:
				{
					string[] args = new string[] { "fixed_size_buffer_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule fixed-size-buffer-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_unsafe != null) && m_unsafe.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule fixed-size-buffer-modifier

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_fixed_size_buffer_modifier_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_fixed_size_buffer_modifier_2:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_fixed_size_buffer_modifier_3:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_fixed_size_buffer_modifier_4:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_fixed_size_buffer_modifier_5:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_fixed_size_buffer_modifier_6:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: unsafe

					s += m_unsafe.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule fixed-size-buffer-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "fixed_size_buffer_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_fixed_size_buffer_modifier_1:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: new

					s += "new";
				break;
				case production_kind.g_fixed_size_buffer_modifier_2:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: public

					s += "public";
				break;
				case production_kind.g_fixed_size_buffer_modifier_3:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: protected

					s += "protected";
				break;
				case production_kind.g_fixed_size_buffer_modifier_4:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: internal

					s += "internal";
				break;
				case production_kind.g_fixed_size_buffer_modifier_5:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: private

					s += "private";
				break;
				case production_kind.g_fixed_size_buffer_modifier_6:
					// emit syntax tree node associated with production
					// fixed-size-buffer-modifier: unsafe

					s += "unsafe";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule fixed-size-buffer-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			fixed_size_buffer_modifier.production_kind kind = (fixed_size_buffer_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_2:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_3:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_4:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_5:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_6:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: unsafe

						m_unsafe.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_unsafe?.reparent (this);
		}

		//
		// initialize object associated with syntax rule fixed-size-buffer-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_unsafe = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule fixed-size-buffer-modifier

		// counter of all nodes associated with syntax rule fixed-size-buffer-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule fixed-size-buffer-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_unsafe")] public SyntaxTreeToken m_unsafe { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule fixed-size-buffer-modifier

		// delegate function (callback) prototype associated with syntax rule fixed-size-buffer-modifier
		public delegate bool fixed_size_buffer_modifier_Callback (SyntaxTreeCallbackReason reason, fixed_size_buffer_modifier.production_kind kind, fixed_size_buffer_modifier p_fixed_size_buffer_modifier);

		// event associated with syntax rule fixed-size-buffer-modifier
		public event fixed_size_buffer_modifier_Callback fixed_size_buffer_modifier_Event;

		// event trigger associated with syntax rule fixed-size-buffer-modifier
		public bool Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason reason, fixed_size_buffer_modifier.production_kind kind, fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			bool? status = fixed_size_buffer_modifier_Event?.Invoke (reason, kind, p_fixed_size_buffer_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule fixed-size-buffer-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifier
		//

		public void Traverse (fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			if (p_fixed_size_buffer_modifier.isLocked())
				return;
			p_fixed_size_buffer_modifier.dolock();
			fixed_size_buffer_modifier.production_kind kind = (fixed_size_buffer_modifier.production_kind) p_fixed_size_buffer_modifier.kind;
			p_fixed_size_buffer_modifier.turn_reset ();
			if (Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_fixed_size_buffer_modifier))
			switch (kind)
			{
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: new

				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_2:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: public

				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_3:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: protected

				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_4:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: internal

				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_5:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: private

				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_6:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: unsafe

				break;
			}
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_fixed_size_buffer_modifier);
			p_fixed_size_buffer_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule fixed-size-buffer-modifier
		//

		public void TraverseCommon (fixed_size_buffer_modifier p_fixed_size_buffer_modifier)
		{
			fixed_size_buffer_modifier.production_kind kind = (fixed_size_buffer_modifier.production_kind) p_fixed_size_buffer_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_fixed_size_buffer_modifier))
			switch (kind)
			{
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_1:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: new

						TraverseCommon (p_fixed_size_buffer_modifier.m_new);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_2:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: public

						TraverseCommon (p_fixed_size_buffer_modifier.m_public);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_3:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: protected

						TraverseCommon (p_fixed_size_buffer_modifier.m_protected);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_4:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: internal

						TraverseCommon (p_fixed_size_buffer_modifier.m_internal);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_5:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: private

						TraverseCommon (p_fixed_size_buffer_modifier.m_private);
				break;
				case fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_6:
					// traverse syntax tree node associated with production
					// fixed-size-buffer-modifier: unsafe

						TraverseCommon (p_fixed_size_buffer_modifier.m_unsafe);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_fixed_size_buffer_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule fixed-size-buffer-modifier

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: new

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_1 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 1);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_1, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: public

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_2 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 2);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_2, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: protected

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_3 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 3);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_3, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: internal

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_4 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 4);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_4, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: private

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_5 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 5);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_5, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// fixed-size-buffer-modifier: unsafe

		//

		public fixed_size_buffer_modifier fixed_size_buffer_modifier_6 (SyntaxTreeToken p_token)
		{
			fixed_size_buffer_modifier p_fixed_size_buffer_modifier_ref = new fixed_size_buffer_modifier(p_token, 6);
			p_token.parent = p_fixed_size_buffer_modifier_ref;
			Raise_fixed_size_buffer_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, fixed_size_buffer_modifier.production_kind.g_fixed_size_buffer_modifier_6, p_fixed_size_buffer_modifier_ref);
			return p_fixed_size_buffer_modifier_ref;
		}
		#endregion
	};
}
